// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Account;

/// <summary>
/// The request descriptions of the operations of the <c language="text">Account</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class AccountOperations
{
    /// <summary>
    /// Create a new API key associated with your account.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /frontend/account/api-keys</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastAccountApiKeyCreateRequest, AzuraCastAccountNewApiKey> AddMyApiKey { get; } = new
    (
        operationId: "addMyApiKey",
        method: HttpMethod.Post,
        pathTemplate: "/frontend/account/api-keys",
        scope: AzuraCastOperationScope.Account,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastAccountApiKeyCreateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAccountNewApiKey
    );

    /// <summary>
    /// Change the password of your account.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /frontend/account/password</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastChangePasswordRequest, AzuraCastStatus> ChangeMyPassword { get; } = new
    (
        operationId: "changeMyPassword",
        method: HttpMethod.Put,
        pathTemplate: "/frontend/account/password",
        scope: AzuraCastOperationScope.Account,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastChangePasswordRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Delete a specified passkey by ID.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /frontend/account/passkey/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteAccountPasskey { get; } = new
    (
        operationId: "deleteAccountPasskey",
        method: HttpMethod.Delete,
        pathTemplate: "/frontend/account/passkey/{id}",
        scope: AzuraCastOperationScope.Account,
        sendsApiKey: true,
        parameters: [new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Delete a single API key associated with your account.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /frontend/account/api-key/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteMyApiKey { get; } = new
    (
        operationId: "deleteMyApiKey",
        method: HttpMethod.Delete,
        pathTemplate: "/frontend/account/api-key/{id}",
        scope: AzuraCastOperationScope.Account,
        sendsApiKey: true,
        parameters: [new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Remove two-factor authentication from your account.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /frontend/account/two-factor</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteMyTwoFactor { get; } = new
    (
        operationId: "deleteMyTwoFactor",
        method: HttpMethod.Delete,
        pathTemplate: "/frontend/account/two-factor",
        scope: AzuraCastOperationScope.Account,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Get the details of a single passkey.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /frontend/account/passkey/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastAccountPasskey> GetAccountGetPasskey { get; } = new
    (
        operationId: "getAccountGetPasskey",
        method: HttpMethod.Get,
        pathTemplate: "/frontend/account/passkey/{id}",
        scope: AzuraCastOperationScope.Account,
        sendsApiKey: true,
        parameters: [new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAccountPasskey
    );

    /// <summary>
    /// List currently registered passkeys.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /frontend/account/passkeys</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastAccountPasskey>> GetAccountListPasskeys { get; } = new
    (
        operationId: "getAccountListPasskeys",
        method: HttpMethod.Get,
        pathTemplate: "/frontend/account/passkeys",
        scope: AzuraCastOperationScope.Account,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastAccountPasskey
    );

    /// <summary>
    /// List currently registered passkeys.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /frontend/account/passkeys</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastAccountPasskey>> GetAccountListPasskeysPage { get; } = new
    (
        operationId: "getAccountListPasskeys",
        method: HttpMethod.Get,
        pathTemplate: "/frontend/account/passkeys",
        scope: AzuraCastOperationScope.Account,
        sendsApiKey: true,
        parameters:
        [
            new(name: "per_page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastAccountPasskey
    );

    /// <summary>
    /// Get registration details for WebAuthn registration.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /frontend/account/webauthn/register</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastAccountWebAuthnRegistration> GetAccountWebAuthnRegister { get; } = new
    (
        operationId: "getAccountWebAuthnRegister",
        method: HttpMethod.Get,
        pathTemplate: "/frontend/account/webauthn/register",
        scope: AzuraCastOperationScope.Account,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAccountWebAuthnRegistration
    );

    /// <summary>
    /// Show the details for your current logged-in account.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /frontend/account/me</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastAccountMe> GetMe { get; } = new
    (
        operationId: "getMe",
        method: HttpMethod.Get,
        pathTemplate: "/frontend/account/me",
        scope: AzuraCastOperationScope.Account,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAccountMe
    );

    /// <summary>
    /// Retrieve details for a single API key.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /frontend/account/api-key/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastApiKey> GetMyApiKey { get; } = new
    (
        operationId: "getMyApiKey",
        method: HttpMethod.Get,
        pathTemplate: "/frontend/account/api-key/{id}",
        scope: AzuraCastOperationScope.Account,
        sendsApiKey: true,
        parameters: [new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastApiKey
    );

    /// <summary>
    /// List all API keys associated with your account.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /frontend/account/api-keys</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastApiKey>> GetMyApiKeys { get; } = new
    (
        operationId: "getMyApiKeys",
        method: HttpMethod.Get,
        pathTemplate: "/frontend/account/api-keys",
        scope: AzuraCastOperationScope.Account,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastApiKey
    );

    /// <summary>
    /// List all API keys associated with your account.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /frontend/account/api-keys</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastApiKey>> GetMyApiKeysPage { get; } = new
    (
        operationId: "getMyApiKeys",
        method: HttpMethod.Get,
        pathTemplate: "/frontend/account/api-keys",
        scope: AzuraCastOperationScope.Account,
        sendsApiKey: true,
        parameters:
        [
            new(name: "per_page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastApiKey
    );

    /// <summary>
    /// Get the current two-factor authentication status of your account.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /frontend/account/two-factor</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastAccountTwoFactorStatus> GetMyTwoFactor { get; } = new
    (
        operationId: "getMyTwoFactor",
        method: HttpMethod.Get,
        pathTemplate: "/frontend/account/two-factor",
        scope: AzuraCastOperationScope.Account,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAccountTwoFactorStatus
    );

    /// <summary>
    /// Register a new two-factor authentication method.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /frontend/account/two-factor</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastAccountTwoFactorUpdateRequest, AzuraCastAccountTwoFactorRegistrationResult> PutAccountTwoFactor { get; } = new
    (
        operationId: "putAccountTwoFactor",
        method: HttpMethod.Put,
        pathTemplate: "/frontend/account/two-factor",
        scope: AzuraCastOperationScope.Account,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastAccountTwoFactorUpdateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAccountTwoFactorRegistrationResult
    );

    /// <summary>
    /// Submit a new registration request for WebAuthn.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /frontend/account/webauthn/register</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastAccountWebAuthnRegistrationUpdateRequest, AzuraCastStatus> PutAccountWebAuthnRegister { get; } = new
    (
        operationId: "putAccountWebAuthnRegister",
        method: HttpMethod.Put,
        pathTemplate: "/frontend/account/webauthn/register",
        scope: AzuraCastOperationScope.Account,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastAccountWebAuthnRegistrationUpdateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Save changes to your logged in account.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /frontend/account/me</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastAccountMeUpdateRequest, AzuraCastStatus> PutMe { get; } = new
    (
        operationId: "putMe",
        method: HttpMethod.Put,
        pathTemplate: "/frontend/account/me",
        scope: AzuraCastOperationScope.Account,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastAccountMeUpdateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );
}
