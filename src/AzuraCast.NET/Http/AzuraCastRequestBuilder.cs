using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Mime;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Http;

/// <summary>
/// Builds the request of one operation from its description and the typed values of an area method, escaping every path segment and every query key and value.
/// </summary>
/// <typeparam name="TBody">The body type of the description.</typeparam>
/// <typeparam name="TResponse">The answer type of the description.</typeparam>
/// <remarks>
/// A value goes where the description puts the parameter of that name, so a method calls <see cref="With(string, string)"/> without saying whether it is a path or a query value.
/// A value of <see langword="null"/> leaves an optional parameter out.
/// A date and time is written as UTC ISO 8601, a calendar date as <c language="text">yyyy-MM-dd</c>, a truth value as <c language="text">true</c> or <c language="text">false</c> and a member of an enum as the API spells it.
/// A station is its ID or its short name, so the method passes either as the value of <c language="text">station_id</c>.
/// A parameter that the description types as text takes a value of every type, because the document leaves an ID or a date as plain text.
/// A parameter of any other type takes only a value of its own type, except that a number also takes a whole number, and the builder throws an <see cref="System.InvalidOperationException"/> that names the operation and the parameter for another one.
/// A whole number in the path is an ID, so the builder refuses one of zero or less with an <see cref="System.ArgumentOutOfRangeException"/> that names the argument of the area method, and no area method checks an ID itself.
/// </remarks>
internal sealed class AzuraCastRequestBuilder<TBody, TResponse>
{
    private const string DateFormat = "yyyy-MM-dd";

    /// <summary>
    /// The round-trip form of a UTC time, written by hand, because <c language="text">O</c> writes the offset of a <see cref="DateTimeOffset"/> as <c language="text">+00:00</c> instead of <c language="text">Z</c>.
    /// </summary>
    private const string DateTimeFormat = "yyyy-MM-dd'T'HH:mm:ss.fffffff'Z'";

    private readonly Dictionary<string, string> _values = [with(StringComparer.Ordinal)];
    private readonly Dictionary<string, string> _texts = [with(StringComparer.Ordinal)];
    private readonly Dictionary<string, AzuraCastFilePart> _files = [with(StringComparer.Ordinal)];
    private TBody? _body;
    private bool _hasBody;
    private KeyValuePair<string, string>? _cookie;

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastRequestBuilder{TBody, TResponse}"/> class.
    /// </summary>
    /// <param name="description">The description of the operation to call.</param>
    public AzuraCastRequestBuilder(AzuraCastTypedRequestDescription<TBody, TResponse> description)
    {
        ArgumentNullException.ThrowIfNull(description);

        Description = description;
    }

    /// <summary>
    /// Gets the description of the operation to call.
    /// </summary>
    public AzuraCastTypedRequestDescription<TBody, TResponse> Description { get; }

    /// <summary>
    /// Sets a text parameter, such as a station's short name or a file path.
    /// </summary>
    /// <param name="name">The name of the parameter as the description spells it.</param>
    /// <param name="value">The value, or <see langword="null"/> to leave an optional parameter out.</param>
    /// <returns>The same builder.</returns>
    /// <exception cref="System.ArgumentNullException">A path value is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException">The description has no parameter of that name, or a path value is empty or is a dot segment.</exception>
    /// <exception cref="System.InvalidOperationException">The description gives the parameter a type that does not take text.</exception>
    public AzuraCastRequestBuilder<TBody, TResponse> With(string name, string? value)
        => Set(name, value, AzuraCastParameterType.String);

    /// <summary>
    /// Sets a whole-number parameter, such as a station's ID.
    /// </summary>
    /// <param name="name">The name of the parameter as the description spells it.</param>
    /// <param name="value">The value, or <see langword="null"/> to leave an optional parameter out.</param>
    /// <param name="argumentName">The name of the argument that holds the value, which the compiler fills in and which the exception for an ID of zero or less names.</param>
    /// <returns>The same builder.</returns>
    /// <exception cref="System.ArgumentNullException">A path value is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException">The description has no parameter of that name.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException">The parameter goes into the path and the value is zero or less.</exception>
    /// <exception cref="System.InvalidOperationException">The description gives the parameter a type that does not take a whole number.</exception>
    public AzuraCastRequestBuilder<TBody, TResponse> With(string name, long? value, [CallerArgumentExpression(nameof(value))] string? argumentName = null)
    {
        AzuraCastRequestParameter parameter = FindParameter(name, AzuraCastParameterType.Integer);
        if (parameter.Location is AzuraCastParameterLocation.Path && value is long id)
        {
#pragma warning disable S3236 // The name is the argument of the area method, which the compiler filled in at its call of With (2026-12-21).
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, argumentName ?? name);
#pragma warning restore S3236
        }

        return Store(parameter, value?.ToString(CultureInfo.InvariantCulture));
    }

    /// <summary>
    /// Sets a truth value parameter.
    /// </summary>
    /// <param name="name">The name of the parameter as the description spells it.</param>
    /// <param name="value">The value, or <see langword="null"/> to leave an optional parameter out.</param>
    /// <returns>The same builder.</returns>
    /// <exception cref="System.ArgumentNullException">A path value is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException">The description has no parameter of that name.</exception>
    /// <exception cref="System.InvalidOperationException">The description gives the parameter a type that does not take a truth value.</exception>
    public AzuraCastRequestBuilder<TBody, TResponse> With(string name, bool? value)
        => Set(name, FormatBoolean(value), AzuraCastParameterType.Boolean);

    /// <summary>
    /// Sets a date and time parameter, written in UTC.
    /// </summary>
    /// <param name="name">The name of the parameter as the description spells it.</param>
    /// <param name="value">The value, or <see langword="null"/> to leave an optional parameter out.</param>
    /// <returns>The same builder.</returns>
    /// <exception cref="System.ArgumentNullException">A path value is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException">The description has no parameter of that name.</exception>
    /// <exception cref="System.InvalidOperationException">The description gives the parameter a type that does not take a date and time.</exception>
    public AzuraCastRequestBuilder<TBody, TResponse> With(string name, DateTimeOffset? value)
        => Set(name, value?.ToUniversalTime().ToString(DateTimeFormat, CultureInfo.InvariantCulture), AzuraCastParameterType.DateTime);

    /// <summary>
    /// Sets a calendar date parameter.
    /// </summary>
    /// <param name="name">The name of the parameter as the description spells it.</param>
    /// <param name="value">The value, or <see langword="null"/> to leave an optional parameter out.</param>
    /// <returns>The same builder.</returns>
    /// <exception cref="System.ArgumentNullException">A path value is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException">The description has no parameter of that name.</exception>
    /// <exception cref="System.InvalidOperationException">The description gives the parameter a type that does not take a calendar date.</exception>
    public AzuraCastRequestBuilder<TBody, TResponse> With(string name, DateOnly? value)
        => Set(name, value?.ToString(DateFormat, CultureInfo.InvariantCulture), AzuraCastParameterType.Date);

    /// <summary>
    /// Sets a parameter that takes a member of an enum, written as the API spells it.
    /// </summary>
    /// <typeparam name="TEnum">The generated enum of the parameter.</typeparam>
    /// <param name="name">The name of the parameter as the description spells it.</param>
    /// <param name="value">The value, or <see langword="null"/> to leave an optional parameter out.</param>
    /// <returns>The same builder.</returns>
    /// <exception cref="System.ArgumentNullException">A path value is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException">The description has no parameter of that name.</exception>
    /// <exception cref="System.InvalidOperationException">The description gives the parameter a type that does not take text.</exception>
    public AzuraCastRequestBuilder<TBody, TResponse> With<TEnum>(string name, TEnum? value)
        where TEnum : struct, Enum
        => Set(name, FormatEnum(value), AzuraCastParameterType.String);

    /// <summary>
    /// Sets the direction of a list that sorts by one field alone, together with that field, because the server reads the direction only with a field.
    /// </summary>
    /// <param name="field">The field as the API spells it.</param>
    /// <param name="order">The direction, or <see langword="null"/> to leave both parameters out.</param>
    /// <returns>The same builder.</returns>
    /// <exception cref="System.ArgumentException">The description has no sorting parameters.</exception>
    public AzuraCastRequestBuilder<TBody, TResponse> WithSortOrder(string field, AzuraCastSortOrder? order)
    {
        string? sort = (order is null) ? null : field;

        With(AzuraCastParameterNames.Sort, sort);
        return With(AzuraCastParameterNames.SortOrder, order);
    }

    /// <summary>
    /// Sets the number and the size of the page of a list.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <returns>The same builder.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException">The description has no paging parameters.</exception>
    public AzuraCastRequestBuilder<TBody, TResponse> WithPage(AzuraCastPageRequest page)
    {
        ArgumentNullException.ThrowIfNull(page);

        With(AzuraCastParameterNames.PerPage, page.Size);
        return With(AzuraCastParameterNames.Page, page.Number);
    }

    /// <summary>
    /// Sets the JSON body.
    /// </summary>
    /// <param name="body">The request record to send.</param>
    /// <returns>The same builder.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="body"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.InvalidOperationException">The operation takes no JSON body.</exception>
    public AzuraCastRequestBuilder<TBody, TResponse> WithBody(TBody body)
    {
        ArgumentNullException.ThrowIfNull(body);
        if (Description.BodyKind is not AzuraCastBodyKind.Json)
            throw new InvalidOperationException($"{Description.OperationId} takes no JSON body.");

        _body = body;
        _hasBody = true;
        return this;
    }

    /// <summary>
    /// Sets a file part of the multipart body, which is streamed from the current position of the stream and never buffered, and which the request leaves open.
    /// </summary>
    /// <param name="name">The name of the part as the description spells it.</param>
    /// <param name="content">The readable stream that holds the file.</param>
    /// <param name="fileName">The name of the file to send.</param>
    /// <param name="mediaType">
    /// The media type of the file, or <see langword="null"/> to let the library choose: the type that <c language="text">System.Net.Mime.MediaTypeMap</c> of .NET 11 gives the extension of <paramref name="fileName"/>, otherwise <c language="text">application/octet-stream</c>.
    /// </param>
    /// <returns>The same builder.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="content"/> or <paramref name="fileName"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException">The description has no file part of that name, the stream is not readable, the file name is empty or white space, or the media type is not valid.</exception>
    public AzuraCastRequestBuilder<TBody, TResponse> WithFile(string name, Stream content, string fileName, string? mediaType = null)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        EnsurePart(name, isFile: true);
        if (!content.CanRead)
            throw new ArgumentException(AzuraCastUploadContent.UnreadableStreamMessage, nameof(content));

        if (mediaType is not null && !MediaTypeHeaderValue.TryParse(mediaType, out _))
            throw new ArgumentException(AzuraCastFileContent.InvalidMediaTypeMessage, nameof(mediaType));

        _files[name] = new AzuraCastFilePart(content, fileName, mediaType);
        return this;
    }

    /// <summary>
    /// Sets a file part that the server also takes in chunks, which the sender splits when the file is larger than one chunk.
    /// </summary>
    /// <param name="name">The name of the part as the description spells it.</param>
    /// <param name="content">The readable stream that holds the file.</param>
    /// <param name="fileName">The name of the file to send.</param>
    /// <param name="mediaType">The media type of the file, or <see langword="null"/> to let the library choose as <see cref="WithFile"/> does.</param>
    /// <param name="progress">The object that receives the number of bytes that the server has confirmed, or <see langword="null"/> to report nothing.</param>
    /// <returns>The same builder.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="content"/> or <paramref name="fileName"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException">The description has no file part of that name, the stream is not readable, the file name is empty or white space, or the media type is not valid.</exception>
    /// <remarks>
    /// Use it only where the server reads the fields of the Flow protocol, because another operation stores one chunk as the whole file.
    /// </remarks>
    public AzuraCastRequestBuilder<TBody, TResponse> WithChunkedFile(string name, Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null)
    {
        WithFile(name, content, fileName, mediaType);
        AzuraCastFilePart file = _files[name];
        file.IsChunked = true;
        if (progress is not null)
            file.Progress = new AzuraCastUploadProgress(progress);

        return this;
    }

    /// <summary>
    /// Gets the stream of the file part that may go in chunks, or <see langword="null"/> when the request has none.
    /// </summary>
    public Stream? ChunkedStream
        => FindChunkedFile()?.Stream;

    /// <summary>
    /// Gets the reporter of the progress of the file part that may go in chunks, or <see langword="null"/> when the caller passed no progress object.
    /// </summary>
    public AzuraCastUploadProgress? UploadProgress
        => FindChunkedFile()?.Progress;

    /// <summary>
    /// Sets a text part of the multipart body.
    /// </summary>
    /// <param name="name">The name of the part as the description spells it.</param>
    /// <param name="value">The text, or <see langword="null"/> to leave an optional part out.</param>
    /// <returns>The same builder.</returns>
    /// <exception cref="System.ArgumentException">The description has no text part of that name.</exception>
    public AzuraCastRequestBuilder<TBody, TResponse> WithText(string name, string? value)
    {
        EnsurePart(name, isFile: false);
        if (value is null)
        {
            _texts.Remove(name);
        }
        else
        {
            _texts[name] = value;
        }

        return this;
    }

    /// <summary>
    /// Sets a cookie that this request alone sends, to the origin of its connection.
    /// </summary>
    /// <param name="name">The name of the cookie.</param>
    /// <param name="value">The value of the cookie, which the area method checked with <see cref="AzuraCastCookieArgument"/>.</param>
    /// <returns>The same builder.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="name"/> or <paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="name"/> or <paramref name="value"/> is empty or white space.</exception>
    public AzuraCastRequestBuilder<TBody, TResponse> WithCookie(string name, string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        _cookie = KeyValuePair.Create(name, value);
        return this;
    }

    /// <summary>
    /// Sets a cookie that the sender reads from a successful answer of JSON data, which fails without it.
    /// </summary>
    /// <param name="cookie">The cookie, which holds its value after the call.</param>
    /// <returns>The same builder.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="cookie"/> is <see langword="null"/>.</exception>
    public AzuraCastRequestBuilder<TBody, TResponse> WithAnswerCookie(AzuraCastAnswerCookie cookie)
    {
        ArgumentNullException.ThrowIfNull(cookie);

        AnswerCookie = cookie;
        return this;
    }

    /// <summary>
    /// Gets the cookie that the sender reads from the answer, or <see langword="null"/> when the call reads none.
    /// </summary>
    public AzuraCastAnswerCookie? AnswerCookie { get; private set; }

    /// <summary>
    /// Creates the request message for a connection: the absolute URL, the body, the accept header and the connection and the cookie in the options of the message.
    /// </summary>
    /// <param name="connection">The connection whose base address the URL starts with.</param>
    /// <param name="chunk">The chunk that takes the place of the stream of the file part that may go in chunks, or <see langword="null"/> to send that stream.</param>
    /// <returns>The request message, which the caller disposes.</returns>
    /// <exception cref="System.InvalidOperationException">A required parameter, the body or a required part is not set.</exception>
    public HttpRequestMessage Build(AzuraCastConnection connection, AzuraCastUploadChunk? chunk = null)
    {
        ArgumentNullException.ThrowIfNull(connection);

        Uri requestUri = CreateUri(connection);
        HttpContent? content = CreateContent(chunk);
        HttpRequestMessage request = new(Description.Method, requestUri) { Content = content };
        if (Description.ResponseKind is AzuraCastResponseKind.Json or AzuraCastResponseKind.Status)
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));

        request.Options.Set(AzuraCastRequestOptions.Connection, connection);
        request.Options.Set(AzuraCastRequestOptions.SendsApiKey, Description.SendsApiKey);
        if (_cookie is { } cookie)
            request.Options.Set(AzuraCastRequestOptions.Cookie, cookie);

        return request;
    }

    /// <summary>
    /// Creates the absolute URL of the request for a connection without a request message, for an address that a caller opens or hands on.
    /// </summary>
    /// <param name="connection">The connection whose base address the URL starts with.</param>
    /// <returns>The URL, which holds no key.</returns>
    /// <exception cref="System.InvalidOperationException">A required parameter is not set.</exception>
    public Uri BuildUri(AzuraCastConnection connection)
    {
        ArgumentNullException.ThrowIfNull(connection);

        return CreateUri(connection);
    }

    private AzuraCastFilePart? FindChunkedFile()
    {
        foreach (AzuraCastFilePart file in _files.Values)
        {
            if (file.IsChunked)
                return file;
        }

        return null;
    }

    private AzuraCastRequestBuilder<TBody, TResponse> Set(string name, string? text, AzuraCastParameterType valueType)
        => Store(FindParameter(name, valueType), text);

    private AzuraCastRequestBuilder<TBody, TResponse> Store(AzuraCastRequestParameter parameter, string? text)
    {
        if (parameter.Location is AzuraCastParameterLocation.Path)
            AzuraCastPathArgument.Validate(text, parameter.Name);

        if (text is null)
        {
            _values.Remove(parameter.Name);
        }
        else
        {
            _values[parameter.Name] = text;
        }

        return this;
    }

    private static string? FormatBoolean(bool? value)
        => value switch
        {
            true => "true",
            false => "false",
            _ => null
        };

    private static string? FormatEnum<TEnum>(TEnum? value)
        where TEnum : struct, Enum
    {
        return (value is TEnum member)
            ? JsonSerializer.SerializeToElement(member, AzuraCastJsonContext.Default.Options.GetTypeInfo<TEnum>()).ToString()
            : null;
    }

    private static bool Accepts(AzuraCastParameterType declared, AzuraCastParameterType valueType)
        => declared is AzuraCastParameterType.String || declared == valueType || (declared is AzuraCastParameterType.Number && valueType is AzuraCastParameterType.Integer);

    private AzuraCastRequestParameter FindParameter(string name, AzuraCastParameterType valueType)
    {
        AzuraCastRequestParameter parameter = FindParameter(name);
        return (Accepts(parameter.Type, valueType))
            ? parameter
            : throw new InvalidOperationException($"{Description.OperationId} takes {parameter.Type} for the parameter {name}, not {valueType}.");
    }

    private AzuraCastRequestParameter FindParameter(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        for (int index = 0; index < Description.Parameters.Count; index++)
        {
            AzuraCastRequestParameter parameter = Description.Parameters[index];
            if (string.Equals(parameter.Name, name, StringComparison.Ordinal))
                return parameter;
        }

        throw new ArgumentException($"{Description.OperationId} has no parameter {name}.", nameof(name));
    }

    private void EnsurePart(string name, bool isFile)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        for (int index = 0; index < Description.FormParts.Count; index++)
        {
            AzuraCastFormPart part = Description.FormParts[index];
            if (string.Equals(part.Name, name, StringComparison.Ordinal) && part.IsFile == isFile)
                return;
        }

        string kind = (isFile) ? "file" : "text";

        throw new ArgumentException($"{Description.OperationId} has no {kind} part {name}.", nameof(name));
    }

    private Uri CreateUri(AzuraCastConnection connection)
    {
        StringBuilder builder = new(connection.BaseAddress.AbsoluteUri);
        builder.Append(AzuraCastConnection.ApiSegment);
        AppendPath(builder);
        AppendQuery(builder);
        return new Uri(builder.ToString(), UriKind.Absolute);
    }

    private void AppendPath(StringBuilder builder)
    {
        ReadOnlySpan<char> rest = Description.PathTemplate;
        while (!rest.IsEmpty)
        {
            int open = rest.IndexOf('{');
            if (open is < 0)
            {
                builder.Append(rest);
                return;
            }

            int close = rest[open..].IndexOf('}') + open;
            builder.Append(rest[..open]);
            builder.Append(Uri.EscapeDataString(GetRequired(rest[(open + 1)..close].ToString())));
            rest = rest[(close + 1)..];
        }
    }

    private void AppendQuery(StringBuilder builder)
    {
        char separator = '?';
        foreach (AzuraCastRequestParameter parameter in Description.Parameters)
        {
            if (parameter.Location is not AzuraCastParameterLocation.Query)
                continue;

            if (!_values.TryGetValue(parameter.Name, out string? value))
            {
                if (parameter.IsRequired)
                    throw new InvalidOperationException($"{Description.OperationId} needs the query parameter {parameter.Name}.");

                continue;
            }

            builder.Append(separator).Append(Uri.EscapeDataString(parameter.Name)).Append('=').Append(Uri.EscapeDataString(value));
            separator = '&';
        }
    }

    private string GetRequired(string name)
        => (_values.TryGetValue(name, out string? value))
            ? value
            : throw new InvalidOperationException($"{Description.OperationId} needs the path parameter {name}.");

#pragma warning disable CA2000 // The request that Build creates owns the content (2026-12-13).
    private HttpContent? CreateContent(AzuraCastUploadChunk? chunk)
        => Description.BodyKind switch
        {
            AzuraCastBodyKind.Json => CreateJsonContent(),
            AzuraCastBodyKind.Multipart => CreateMultipartContent(chunk),
            AzuraCastBodyKind.None or _ => null
        };
#pragma warning restore CA2000

    private JsonContent CreateJsonContent()
    {
        JsonTypeInfo<TBody> typeInfo = Description.BodyTypeInfo ?? throw new InvalidOperationException($"{Description.OperationId} has no type information for its body.");
        return (_hasBody && _body is not null)
            ? JsonContent.Create(_body, typeInfo)
            : throw new InvalidOperationException($"{Description.OperationId} needs a body.");
    }

    private MultipartFormDataContent CreateMultipartContent(AzuraCastUploadChunk? chunk)
    {
        foreach (AzuraCastFormPart part in Description.FormParts)
        {
            bool isSet = (part.IsFile) ? _files.ContainsKey(part.Name) : _texts.ContainsKey(part.Name);

            if (part.IsRequired && !isSet)
                throw new InvalidOperationException($"{Description.OperationId} needs the part {part.Name}.");
        }

        MultipartFormDataContent form = [];
#pragma warning disable CA2000 // The form owns the parts it holds and disposes them (2026-12-13).
        try
        {
            foreach (AzuraCastFormPart part in Description.FormParts)
            {
                if (part.IsFile && _files.TryGetValue(part.Name, out AzuraCastFilePart? file))
                {
                    string? mediaType = file.MediaType;
                    mediaType ??= MediaTypeMap.GetMediaType(file.FileName);
                    AzuraCastFileContent content;
                    if (file.IsChunked && chunk is not null)
                    {
                        if (!chunk.IsWholeFile)
                            chunk.AddFields(form, file.FileName);

                        content = new AzuraCastBufferedContent(chunk.Data, mediaType);
                    }
                    else
                    {
                        content = new AzuraCastUploadContent(file.Stream, mediaType);
                    }

                    content.AddTo(form, part.Name, file.FileName);
                }
                else if (!part.IsFile && _texts.TryGetValue(part.Name, out string? text))
                {
                    form.Add(new StringContent(text, Encoding.UTF8), part.Name);
                }
            }
        }
        catch
        {
            form.Dispose();
            throw;
        }
#pragma warning restore CA2000

        return form;
    }
}
