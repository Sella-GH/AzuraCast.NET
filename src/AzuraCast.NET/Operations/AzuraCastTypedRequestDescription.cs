using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json.Serialization.Metadata;

namespace AzuraCast.Api.Operations;

/// <summary>
/// A request description with the types of its body and its answer, so the method of an area class that no longer fits an operation fails to compile.
/// </summary>
/// <typeparam name="TBody">The request type of a JSON body, <see cref="AzuraCastMultipartContent"/> for a multipart body, or <see cref="AzuraCastNoContent"/> for none.</typeparam>
/// <typeparam name="TResponse">The type of a JSON answer, <see cref="string"/> for text, <see cref="AzuraCastBinaryContent"/> for a download or an image, or <see cref="AzuraCastNoContent"/> for none.</typeparam>
internal sealed class AzuraCastTypedRequestDescription<TBody, TResponse> : AzuraCastRequestDescription
{
    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastTypedRequestDescription{TBody, TResponse}"/> class.
    /// </summary>
    /// <param name="operationId">The <c language="text">operationId</c> of the operation in the document.</param>
    /// <param name="method">The HTTP method.</param>
    /// <param name="pathTemplate">The path template of the document, relative to the base address of the API.</param>
    /// <param name="scope">Who may call the operation.</param>
    /// <param name="sendsApiKey">Whether the operation sends the API key.</param>
    /// <param name="parameters">The path and query parameters, the path parameters first in the order of the path template.</param>
    /// <param name="bodyKind">The kind of the body the operation sends.</param>
    /// <param name="formParts">The parts of a multipart body, or an empty list for any other kind.</param>
    /// <param name="bodyTypeInfo">The type information of the JSON body, or <see langword="null"/> when the body is not JSON.</param>
    /// <param name="responseKind">The kind of the answer the operation returns on success.</param>
    /// <param name="responseTypeInfo">The type information of the JSON or status answer, or <see langword="null"/> for any other answer.</param>
    /// <exception cref="System.ArgumentException">The identifier or the path template is empty, or the type information does not fit the kinds.</exception>
    /// <exception cref="System.ArgumentNullException">The method, the parameters or the form parts are <see langword="null"/>.</exception>
    public AzuraCastTypedRequestDescription
    (
        string operationId,
        HttpMethod method,
        string pathTemplate,
        AzuraCastOperationScope scope,
        bool sendsApiKey,
        IReadOnlyList<AzuraCastRequestParameter> parameters,
        AzuraCastBodyKind bodyKind,
        IReadOnlyList<AzuraCastFormPart> formParts,
        JsonTypeInfo<TBody>? bodyTypeInfo,
        AzuraCastResponseKind responseKind,
        JsonTypeInfo<TResponse>? responseTypeInfo
    )
        : base(operationId, method, pathTemplate, scope, sendsApiKey, parameters, bodyKind, formParts, responseKind)
    {
        if ((bodyKind is AzuraCastBodyKind.Json) != (bodyTypeInfo is not null))
            throw new ArgumentException($"{operationId}: a JSON body has type information, and any other body has none.", nameof(bodyTypeInfo));

        if ((responseKind is AzuraCastResponseKind.Json or AzuraCastResponseKind.Status) != (responseTypeInfo is not null))
            throw new ArgumentException($"{operationId}: a JSON or status answer has type information, and any other answer has none.", nameof(responseTypeInfo));

        BodyTypeInfo = bodyTypeInfo;
        ResponseTypeInfo = responseTypeInfo;
    }

    /// <summary>
    /// Gets the type information of the JSON body, or <see langword="null"/> when the body is not JSON.
    /// </summary>
    public JsonTypeInfo<TBody>? BodyTypeInfo { get; }

    /// <summary>
    /// Gets the type information of the JSON answer, or <see langword="null"/> when the answer is not JSON.
    /// </summary>
    public JsonTypeInfo<TResponse>? ResponseTypeInfo { get; }

    /// <inheritdoc/>
    public override JsonTypeInfo? BodyJsonTypeInfo
        => BodyTypeInfo;

    /// <inheritdoc/>
    public override JsonTypeInfo? ResponseJsonTypeInfo
        => ResponseTypeInfo;
}
