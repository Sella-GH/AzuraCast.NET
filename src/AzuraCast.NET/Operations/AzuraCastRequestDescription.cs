using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json.Serialization.Metadata;

namespace AzuraCast.Api.Operations;

/// <summary>
/// The facts of one operation of the AzuraCast API.
/// </summary>
/// <remarks>
/// A description holds the method, the path template, who may call the operation, its parameters and the kinds of body and answer.
/// The model generator writes one description per operation of the OpenAPI document.
/// A description is data and builds no request.
/// </remarks>
internal abstract class AzuraCastRequestDescription
{
    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastRequestDescription"/> class.
    /// </summary>
    /// <param name="operationId">The <c language="text">operationId</c> of the operation in the document.</param>
    /// <param name="method">The HTTP method.</param>
    /// <param name="pathTemplate">The path template of the document, relative to the base address of the API.</param>
    /// <param name="scope">Who may call the operation.</param>
    /// <param name="sendsApiKey">Whether the operation sends the API key.</param>
    /// <param name="parameters">The path and query parameters, the path parameters first in the order of the path template.</param>
    /// <param name="bodyKind">The kind of the body the operation sends.</param>
    /// <param name="formParts">The parts of a multipart body, or an empty list for any other kind.</param>
    /// <param name="responseKind">The kind of the answer the operation returns on success.</param>
    /// <exception cref="System.ArgumentException"><paramref name="operationId"/> or <paramref name="pathTemplate"/> is empty or white space.</exception>
    /// <exception cref="System.ArgumentNullException"><paramref name="method"/>, <paramref name="parameters"/> or <paramref name="formParts"/> is <see langword="null"/>.</exception>
    private protected AzuraCastRequestDescription
    (
        string operationId,
        HttpMethod method,
        string pathTemplate,
        AzuraCastOperationScope scope,
        bool sendsApiKey,
        IReadOnlyList<AzuraCastRequestParameter> parameters,
        AzuraCastBodyKind bodyKind,
        IReadOnlyList<AzuraCastFormPart> formParts,
        AzuraCastResponseKind responseKind
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(operationId);
        ArgumentNullException.ThrowIfNull(method);
        ArgumentException.ThrowIfNullOrWhiteSpace(pathTemplate);
        ArgumentNullException.ThrowIfNull(parameters);
        ArgumentNullException.ThrowIfNull(formParts);

        OperationId = operationId;
        Method = method;
        PathTemplate = pathTemplate;
        Scope = scope;
        SendsApiKey = sendsApiKey;
        Parameters = parameters;
        BodyKind = bodyKind;
        FormParts = formParts;
        ResponseKind = responseKind;
    }

    /// <summary>
    /// Gets the <c language="text">operationId</c> of the operation in the document.
    /// </summary>
    public string OperationId { get; }

    /// <summary>
    /// Gets the HTTP method.
    /// </summary>
    public HttpMethod Method { get; }

    /// <summary>
    /// Gets the path template of the document, relative to the base address of the API, for example <c language="text">/station/{station_id}/files</c>.
    /// </summary>
    public string PathTemplate { get; }

    /// <summary>
    /// Gets who may call the operation.
    /// </summary>
    public AzuraCastOperationScope Scope { get; }

    /// <summary>
    /// Gets a value that tells whether the operation sends the API key, which an anonymous operation does not.
    /// </summary>
    public bool SendsApiKey { get; }

    /// <summary>
    /// Gets the path and query parameters, the path parameters first in the order of the path template.
    /// </summary>
    public IReadOnlyList<AzuraCastRequestParameter> Parameters { get; }

    /// <summary>
    /// Gets the kind of the body the operation sends.
    /// </summary>
    public AzuraCastBodyKind BodyKind { get; }

    /// <summary>
    /// Gets the parts of a multipart body, which are empty for any other kind.
    /// </summary>
    public IReadOnlyList<AzuraCastFormPart> FormParts { get; }

    /// <summary>
    /// Gets the kind of the answer the operation returns on success.
    /// </summary>
    public AzuraCastResponseKind ResponseKind { get; }

    /// <summary>
    /// Gets the type information of the JSON body, or <see langword="null"/> when the body is not JSON.
    /// </summary>
    public abstract JsonTypeInfo? BodyJsonTypeInfo { get; }

    /// <summary>
    /// Gets the type information of the JSON answer, or <see langword="null"/> when the answer is not JSON.
    /// </summary>
    public abstract JsonTypeInfo? ResponseJsonTypeInfo { get; }

    /// <inheritdoc/>
    public override string ToString()
        => $"{Method} {PathTemplate} ({OperationId})";
}
