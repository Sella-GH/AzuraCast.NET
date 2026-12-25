using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Stations.Media;

using Microsoft.OpenApi;

using Xunit;

namespace AzuraCast.NET.Tests.Contract;

/// <summary>
/// The generated request descriptions against the patched OpenAPI document: every operation has exactly one for its whole answer and a paged one has a second for a page, each says what the document says, and the builder refuses an ID of zero or less for each of their integer path parameters.
/// </summary>
public sealed class RequestDescriptionTests
{
    /// <summary>
    /// The one operation of <c language="text">GeneratorRules.RedirectsToBinary</c>: the document has no 2xx answer for it, because the server redirects to the art, and the description types the answer as binary.
    /// </summary>
    private const string RedirectToArtOperationId = "getStationNowPlayingArt";

    private static readonly IReadOnlyList<AzuraCastRequestDescription> Descriptions = RequestDescriptionList.Collect();
    private static readonly long[] BadIds = [0, -1];
    private static readonly string[] PagingParameters = ["per_page", "page"];

    [Fact]
    public async Task EveryOperationOfTheDocumentHasExactlyOneDescriptionAsync()
    {
        OpenApiDocument document = await PatchedOpenApiDocument.GetDocumentAsync();
        List<OpenApiOperationEntry> entries = OpenApiOperations.List(document);
        string[] expected = [.. entries.Select(static entry => entry.Operation.OperationId!).Order(StringComparer.Ordinal)];
        string[] described = [.. Descriptions.Where(static description => !IsPage(description)).Select(static description => description.OperationId).Order(StringComparer.Ordinal)];
        string[] expectedPages = [.. entries.Where(static entry => entry.IsPaged).Select(static entry => entry.Operation.OperationId!).Order(StringComparer.Ordinal)];
        string[] describedPages = [.. Descriptions.Where(IsPage).Select(static description => description.OperationId).Order(StringComparer.Ordinal)];

        Assert.Equal(OpenApiOperations.OperationCount, expected.Length);
        Assert.Equal(expected, described);
        Assert.NotEmpty(expectedPages);
        Assert.Equal(expectedPages, describedPages);
    }

    [Fact]
    public async Task EveryDescriptionKeepsTheMethodThePathTemplateAndTheParametersOfItsOperationAsync()
    {
        OpenApiDocument document = await PatchedOpenApiDocument.GetDocumentAsync();
        string[] findings = [.. PairsOf(document).SelectMany(static pair => FindShapeDifferences(pair.Entry, pair.Description))];

        Assert.True(findings.Length is 0, string.Join(Environment.NewLine, findings));
    }

    [Fact]
    public async Task AnOperationSendsTheKeyUnlessTheDocumentExemptsItAsync()
    {
        OpenApiDocument document = await PatchedOpenApiDocument.GetDocumentAsync();
        string[] wrong = [.. OpenApiOperations.List(document).Where(static entry => DescriptionsOf(entry.Operation.OperationId!).Any(description => description.SendsApiKey == (entry.Operation.Security is { Count: 0 }))).Select(static entry => entry.ToString())];

        Assert.True(wrong.Length is 0, "Wrong key rule: " + string.Join(", ", wrong));
    }

    [Fact]
    public async Task TheBodyOfEveryDescriptionIsTheBodyOfItsOperationAsync()
    {
        OpenApiDocument document = await PatchedOpenApiDocument.GetDocumentAsync();
        string[] findings = [.. PairsOf(document).SelectMany(static pair => FindBodyDifferences(pair.Entry, pair.Description))];

        Assert.True(findings.Length is 0, string.Join(Environment.NewLine, findings));
    }

    [Fact]
    public async Task TheAnswerOfEveryDescriptionIsTheFirstSuccessAnswerOfItsOperationAsync()
    {
        OpenApiDocument document = await PatchedOpenApiDocument.GetDocumentAsync();
        string[] findings = [.. PairsOf(document).SelectMany(static pair => FindAnswerDifferences(pair.Entry, pair.Description))];

        Assert.True(findings.Length is 0, string.Join(Environment.NewLine, findings));
    }

    [Fact]
    public void ThePageOfAPagedOperationHoldsTheRowsOfItsWholeList()
    {
        string[] findings = [.. Descriptions.Where(IsPage).Select(FindRowDifference).OfType<string>()];

        Assert.True(findings.Length is 0, string.Join(Environment.NewLine, findings));
    }

    [Fact]
    public void TheTypeArgumentsOfADescriptionNameTheBodyAndTheAnswer()
        => Assert.All(Descriptions, AssertTypeArgumentsNameTheBodyAndTheAnswer);

    [Fact]
    public void EveryIntegerPathParameterRefusesAnIdOfZeroOrLess()
    {
        (int checkedParameters, List<string> findings) = RefuseBadIds();

        Assert.True(checkedParameters is > 0, "No description has an integer path parameter.");
        Assert.True(findings.Count is 0, string.Join(Environment.NewLine, findings));
    }

    [Fact]
    public void ADescriptionOfAStationOperationIsReadableData()
    {
        AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStationMedia> description = StationsMediaOperations.GetFile;

        Assert.Equal("getFile", description.OperationId);
        Assert.Equal(HttpMethod.Get, description.Method);
        Assert.Equal("/station/{station_id}/file/{id}", description.PathTemplate);
        Assert.Equal(AzuraCastOperationScope.Station, description.Scope);
        Assert.True(description.SendsApiKey);
        Assert.Equal(["station_id", "id"], [.. description.Parameters.Select(static parameter => parameter.Name)]);
        Assert.Equal(AzuraCastBodyKind.None, description.BodyKind);
        Assert.Equal(AzuraCastResponseKind.Json, description.ResponseKind);
        Assert.NotNull(description.ResponseTypeInfo);
        Assert.Equal(typeof(AzuraCastStationMedia), description.ResponseTypeInfo.Type);
    }

    [Fact]
    public void ADescriptionWithAJsonBodyCarriesTheTrackedTypeInfoOfTheRequestType()
    {
        AzuraCastTypedRequestDescription<AzuraCastStationMediaUpdateRequest, AzuraCastStatus> description = StationsMediaOperations.EditFile;

        Assert.Equal(AzuraCastBodyKind.Json, description.BodyKind);
        Assert.NotNull(description.BodyTypeInfo);
        Assert.Equal(typeof(AzuraCastStatus), description.ResponseTypeInfo!.Type);

        // The type information is the tracked one of the context: only the property that was set is written.
        AzuraCastStationMediaUpdateRequest request = new() { Title = "New title" };
        Assert.Equal("""{"title":"New title"}""", JsonSerializer.Serialize(request, description.BodyTypeInfo));
    }

    [Fact]
    public void ADescriptionWhoseTypeInformationDoesNotFitItsKindIsRefused()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(static () => new AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastNoContent>
        (
            "x", HttpMethod.Get, "/x", AzuraCastOperationScope.Public, sendsApiKey: false, parameters: [], AzuraCastBodyKind.Json, formParts: [], bodyTypeInfo: null, AzuraCastResponseKind.None, responseTypeInfo: null
        ));

        Assert.Equal("bodyTypeInfo", exception.ParamName);
    }

    private static IEnumerable<string> FindShapeDifferences(OpenApiOperationEntry entry, AzuraCastRequestDescription description)
    {
        if (description.Method != entry.Method || !string.Equals(description.PathTemplate, entry.Template, StringComparison.Ordinal))
            yield return $"{entry}: the description says {description}.";

        string[] pathParameters = [.. description.Parameters.Where(static parameter => parameter.Location is AzuraCastParameterLocation.Path).Select(static parameter => parameter.Name)];
        string[] templateNames = [.. PathTemplate.GetSegmentNames(entry.Template).Order(StringComparer.Ordinal)];
        if (!pathParameters.Order(StringComparer.Ordinal).SequenceEqual(templateNames, StringComparer.Ordinal) || description.Parameters.Any(static parameter => parameter.Location is AzuraCastParameterLocation.Path && !parameter.IsRequired))
            yield return $"{entry}: the path parameters {string.Join(", ", pathParameters)} do not match the template.";

        string[] declaredQuery = [.. entry.Parameters.Where(static parameter => parameter.In is ParameterLocation.Query).Select(static parameter => parameter.Name!).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
        if (entry.IsPaged && !IsPage(description))
            declaredQuery = [.. declaredQuery.Except(PagingParameters, StringComparer.Ordinal)];

        string[] describedQuery = [.. description.Parameters.Where(static parameter => parameter.Location is AzuraCastParameterLocation.Query).Select(static parameter => parameter.Name).Order(StringComparer.Ordinal)];
        if (!declaredQuery.SequenceEqual(describedQuery, StringComparer.Ordinal))
            yield return $"{entry}: the query parameters {string.Join(", ", describedQuery)} differ from {string.Join(", ", declaredQuery)}.";
    }

    private static IEnumerable<string> FindBodyDifferences(OpenApiOperationEntry entry, AzuraCastRequestDescription description)
    {
        AzuraCastBodyKind expected = BodyKindOf(entry.Operation);
        if (description.BodyKind != expected)
            yield return $"{entry}: the body is {description.BodyKind}, the document says {expected}.";

        if ((description.BodyKind is AzuraCastBodyKind.Json) != (description.BodyJsonTypeInfo is not null) || (description.BodyKind is AzuraCastBodyKind.Multipart) != (description.FormParts.Count is > 0))
            yield return $"{entry}: the type information or the parts do not fit the kind {description.BodyKind}.";
    }

    private static IEnumerable<string> FindAnswerDifferences(OpenApiOperationEntry entry, AzuraCastRequestDescription description)
    {
        AzuraCastResponseKind expected = ResponseKindOf(entry.Operation);
        if (description.ResponseKind != expected)
            yield return $"{entry}: the answer is {description.ResponseKind}, the document says {expected}.";

        bool hasTypeInfo = description.ResponseKind is AzuraCastResponseKind.Json or AzuraCastResponseKind.Status;
        if (hasTypeInfo != (description.ResponseJsonTypeInfo is not null))
            yield return $"{entry}: the type information does not fit the kind {description.ResponseKind}.";
    }

    private static string? FindRowDifference(AzuraCastRequestDescription page)
    {
        Type row = page.ResponseJsonTypeInfo!.Type.GenericTypeArguments[0];
        Type whole = DescriptionsOf(page.OperationId).Single(static description => !IsPage(description)).ResponseJsonTypeInfo!.Type;
        return (whole == typeof(IReadOnlyList<>).MakeGenericType(row))
            ? null
            : $"{page.OperationId}: the page holds {row.Name}, the whole list is {whole}.";
    }

    private static void AssertTypeArgumentsNameTheBodyAndTheAnswer(AzuraCastRequestDescription description)
    {
        Type[] arguments = description.GetType().GenericTypeArguments;
        Type expectedBody = description.BodyKind switch
        {
            AzuraCastBodyKind.Json => description.BodyJsonTypeInfo!.Type,
            AzuraCastBodyKind.Multipart => typeof(AzuraCastMultipartContent),
            AzuraCastBodyKind.None => typeof(AzuraCastNoContent),
            _ => throw new InvalidOperationException($"{description}: the body kind {description.BodyKind} is unknown.")
        };
        Type expectedResponse = description.ResponseKind switch
        {
            AzuraCastResponseKind.Json or AzuraCastResponseKind.Status => description.ResponseJsonTypeInfo!.Type,
            AzuraCastResponseKind.Text => typeof(string),
            AzuraCastResponseKind.Binary => typeof(AzuraCastBinaryContent),
            AzuraCastResponseKind.None => typeof(AzuraCastNoContent),
            _ => throw new InvalidOperationException($"{description}: the response kind {description.ResponseKind} is unknown.")
        };

        Assert.True(arguments[0] == expectedBody && arguments[1] == expectedResponse, $"{description}: the type arguments are {arguments[0].Name} and {arguments[1].Name}.");
    }

    private static (int CheckedParameters, List<string> Findings) RefuseBadIds()
    {
        List<string> findings = [];
        int checkedParameters = 0;
        foreach (AzuraCastRequestDescription description in Descriptions)
        {
            Type builderType = typeof(AzuraCastRequestBuilder<,>).MakeGenericType(description.GetType().GenericTypeArguments);
            MethodInfo with = builderType.GetMethod(nameof(AzuraCastRequestBuilder<,>.With), [typeof(string), typeof(long?), typeof(string)])!;
            foreach (AzuraCastRequestParameter parameter in description.Parameters.Where(static parameter => parameter is { Location: AzuraCastParameterLocation.Path, Type: AzuraCastParameterType.Integer }))
            {
                checkedParameters++;
                foreach (long id in BadIds)
                {
                    object builder = Activator.CreateInstance(builderType, description)!;
                    TargetInvocationException? thrown = Record.Exception(() => with.Invoke(builder, [parameter.Name, id, "anId"])) as TargetInvocationException;
                    if (thrown?.InnerException is not ArgumentOutOfRangeException { ParamName: "anId" })
                        findings.Add(string.Create(CultureInfo.InvariantCulture, $"{description.OperationId}: {parameter.Name} = {id} threw {thrown?.InnerException?.GetType().Name ?? "nothing"}."));
                }
            }
        }

        return (checkedParameters, findings);
    }

    private static AzuraCastBodyKind BodyKindOf(OpenApiOperation operation)
    {
        string[] media = [.. operation.RequestBody?.Content?.Keys ?? []];
        return media switch
        {
            _ when media.Any(static key => key.Contains("json", StringComparison.OrdinalIgnoreCase)) => AzuraCastBodyKind.Json,
            _ when media.Any(static key => key.StartsWith("multipart/", StringComparison.OrdinalIgnoreCase)) => AzuraCastBodyKind.Multipart,
            _ => AzuraCastBodyKind.None
        };
    }

    private static AzuraCastResponseKind ResponseKindOf(OpenApiOperation operation)
    {
        string? code = operation.Responses!.Keys.Where(static key => key[0] is '2').Order(StringComparer.Ordinal).FirstOrDefault();
        if (code is null)
        {
            return (string.Equals(operation.OperationId, RedirectToArtOperationId, StringComparison.Ordinal))
                ? AzuraCastResponseKind.Binary
                : throw new InvalidOperationException($"{operation.OperationId} documents no 2xx answer.");
        }

        IDictionary<string, IOpenApiMediaType> content = operation.Responses[code].Content ?? new Dictionary<string, IOpenApiMediaType>(StringComparer.Ordinal);
        string? json = content.Keys.FirstOrDefault(static key => key.Contains("json", StringComparison.OrdinalIgnoreCase));
        return content.Count switch
        {
            0 => AzuraCastResponseKind.None,
            _ when json is not null => (IsStatus(content[json].Schema))
                ? AzuraCastResponseKind.Status
                : AzuraCastResponseKind.Json,
            _ when content.Keys.First().StartsWith("text/", StringComparison.OrdinalIgnoreCase) => AzuraCastResponseKind.Text,
            _ => AzuraCastResponseKind.Binary
        };
    }

    private static bool IsStatus(IOpenApiSchema? schema)
        => schema is OpenApiSchemaReference reference && string.Equals(reference.Reference.Id, "Api_Status", StringComparison.Ordinal);

    private static IEnumerable<(OpenApiOperationEntry Entry, AzuraCastRequestDescription Description)> PairsOf(OpenApiDocument document)
        => OpenApiOperations.List(document).SelectMany(static entry => DescriptionsOf(entry.Operation.OperationId!), static (entry, description) => (entry, description));

    private static IEnumerable<AzuraCastRequestDescription> DescriptionsOf(string operationId)
        => Descriptions.Where(description => string.Equals(description.OperationId, operationId, StringComparison.Ordinal));

    private static bool IsPage(AzuraCastRequestDescription description)
        => description.ResponseJsonTypeInfo?.Type is { IsGenericType: true } type && type.GetGenericTypeDefinition() == typeof(AzuraCastPage<>);
}
