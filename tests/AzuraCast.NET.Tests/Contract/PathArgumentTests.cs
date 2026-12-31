using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Stations;

using Microsoft.Extensions.DependencyInjection;

using Xunit;

namespace AzuraCast.NET.Tests.Contract;

/// <summary>
/// Every ID and every text argument that a client method refuses, an ID of zero or less and a path value that is empty or a dot segment among them, is refused for its parameter before the client asks the resolver for a connection.
/// A required text or file that is missing or empty is refused by every method, and a query or a position may be left out.
/// A page method refuses a <see langword="null"/> page at the call, before the caller awaits it.
/// </summary>
public sealed class PathArgumentTests
{
    private static readonly long[] BadIds = [0, -1];
    private static readonly string[] BadTexts = [string.Empty, "."];
    private static readonly NullabilityInfoContext Nullability = new();

    [Fact]
    public async Task EveryIdOfAClientMethodRefusesZeroAndANegativeValueBeforeTheResolverAsync()
    {
        FakeCallCountingResolver mockResolver = new();
        await using ServiceProvider provider = CreateProvider();
        IAzuraCastClient client = provider.GetRequiredService<IAzuraCastClientFactory>().Create(mockResolver);
        await using MemoryStream content = new();

        (int checkedIds, List<string> findings) = await RefuseBadIdsAsync(client, mockResolver, content);

        Assert.True(checkedIds is > 0, "No client method takes an ID.");
        Assert.True(findings.Count is 0, string.Join(Environment.NewLine, findings));
    }

    /// <summary>
    /// A client with a connection finds the text arguments that a method refuses without a request, and the same call through a resolver that always throws must refuse them for the same parameter without asking it.
    /// </summary>
    [Fact]
    public async Task EveryTextArgumentThatAClientMethodRefusesIsRefusedBeforeTheResolverAsync()
    {
        FakeCallCountingResolver mockResolver = new();
        await using ServiceProvider provider = CreateProvider();
        IAzuraCastClient failing = provider.GetRequiredService<IAzuraCastClientFactory>().Create(mockResolver);
        using RecordedAzuraCastClient recorded = new([]);
        await using MemoryStream content = new();

        (int refused, List<string> findings) = await RefuseBadTextsAsync(recorded, failing, mockResolver, content);

        Assert.True(refused is > 0, "No client method refuses a text argument.");
        Assert.True(findings.Count is 0, string.Join(Environment.NewLine, findings));
    }

    /// <summary>
    /// No method takes a required text that is missing or empty, and a file name or a file path of white space is refused too.
    /// </summary>
    [Fact]
    public async Task EveryRequiredTextOrFileThatIsMissingOrEmptyIsRefusedWithoutARequestAsync()
    {
        using RecordedAzuraCastClient recorded = new([]);
        await using MemoryStream content = new();

        (int checkedValues, List<string> findings) = await OmitRequiredValuesAsync(recorded, content);

        Assert.True(checkedValues is > 0, "No client method requires a text or a file.");
        Assert.True(findings.Count is 0, string.Join(Environment.NewLine, findings));
        Assert.Empty(recorded.Handler.ReceivedRequests());
    }

    [Fact]
    public async Task EveryMethodSendsItsRequestWithoutItsQueryOrItsPositionAsync()
    {
        using RecordedAzuraCastClient recorded = new([]);
        await using MemoryStream content = new();

        List<string> findings = await OmitQueriesAndPositionsAsync(recorded, content);

        Assert.NotEmpty(recorded.Handler.ReceivedRequests());
        Assert.True(findings.Count is 0, string.Join(Environment.NewLine, findings));
    }

    private static async Task<(int CheckedValues, List<string> Findings)> OmitRequiredValuesAsync(RecordedAzuraCastClient recorded, Stream content)
    {
        List<string> findings = [];
        int checkedValues = 0;
        foreach ((MethodInfo method, object instance, ParameterInfo required) in Parameters(recorded.Client, static parameter => parameter.ParameterType == typeof(Stream) || (parameter.ParameterType == typeof(string) && !IsNullable(parameter))))
        {
            foreach (object? missing in MissingValues(required))
            {
                checkedValues++;
                Exception? thrown = await CallAsync(method, instance, required, missing, content);
                if (thrown is not ArgumentException exception || !string.Equals(exception.ParamName, required.Name, StringComparison.Ordinal))
                    findings.Add(Describe(method, required, missing, thrown, resolverCalls: 0));
            }
        }

        return (checkedValues, findings);
    }

    private static async Task<List<string>> OmitQueriesAndPositionsAsync(RecordedAzuraCastClient recorded, Stream content)
    {
        List<string> findings = [];
        foreach ((MethodInfo method, object instance, ParameterInfo optional) in Parameters(recorded.Client, IsQueryOrPosition))
        {
            int sent = recorded.Handler.ReceivedRequests().Count;
            Exception? thrown = await CallAsync(method, instance, optional, value: null, content);
            if (recorded.Handler.ReceivedRequests().Count == sent)
                findings.Add(Describe(method, optional, value: null, thrown, resolverCalls: 0));
        }

        return findings;
    }

    private static object?[] MissingValues(ParameterInfo required)
        => required switch
        {
            { ParameterType: Type type } when type == typeof(Stream) => [null],
            { Name: "fileName" or "path" } => [null, string.Empty, " "],
            _ => [null, string.Empty]
        };

    private static bool IsQueryOrPosition(ParameterInfo parameter)
        => parameter is { HasDefaultValue: true, DefaultValue: null } && (parameter.ParameterType == typeof(long?) || parameter.ParameterType.Name.EndsWith("Query", StringComparison.Ordinal));

    private static bool IsNullable(ParameterInfo parameter)
        => Nullability.Create(parameter).WriteState is NullabilityState.Nullable;

    private static async Task<(int CheckedIds, List<string> Findings)> RefuseBadIdsAsync(IAzuraCastClient client, FakeCallCountingResolver resolver, Stream content)
    {
        List<string> findings = [];
        int checkedIds = 0;
        foreach ((MethodInfo method, object instance, ParameterInfo id) in Parameters(client, typeof(long)))
        {
            checkedIds++;
            foreach (long bad in BadIds)
            {
                int calls = resolver.Calls;
                Exception? thrown = await CallAsync(method, instance, id, bad, content);
                if (thrown is not ArgumentOutOfRangeException exception || !string.Equals(exception.ParamName, id.Name, StringComparison.Ordinal) || resolver.Calls != calls)
                    findings.Add(Describe(method, id, bad, thrown, resolver.Calls - calls));
            }
        }

        return (checkedIds, findings);
    }

    private static async Task<(int Refused, List<string> Findings)> RefuseBadTextsAsync(RecordedAzuraCastClient recorded, IAzuraCastClient failing, FakeCallCountingResolver resolver, Stream content)
    {
        List<string> findings = [];
        int refused = 0;
        foreach (((MethodInfo method, object instance, ParameterInfo text), (MethodInfo twinMethod, object twin, _)) in Parameters(recorded.Client, typeof(string)).Zip(Parameters(failing, typeof(string))))
        {
            Assert.Equal(method, twinMethod);
            foreach (string bad in BadTexts)
            {
                int sent = recorded.Handler.ReceivedRequests().Count;
                Exception? refusal = await CallAsync(method, instance, text, bad, content);
                if (refusal is not ArgumentException found || recorded.Handler.ReceivedRequests().Count != sent)
                    continue;

                if (!string.Equals(found.ParamName, text.Name, StringComparison.Ordinal))
                {
                    findings.Add($"{method.DeclaringType?.Name}.{method.Name} with {text.Name} = '{bad}' and a connection refused '{found.ParamName}' instead of its own parameter.");
                    continue;
                }

                refused++;
                int calls = resolver.Calls;
                Exception? thrown = await CallAsync(twinMethod, twin, text, bad, content);
                if (thrown is not ArgumentException exception || !string.Equals(exception.ParamName, text.Name, StringComparison.Ordinal) || resolver.Calls != calls)
                    findings.Add(Describe(method, text, bad, thrown, resolver.Calls - calls));
            }
        }

        return (refused, findings);
    }

    [Fact]
    public void EveryPageMethodRefusesANullPageAtTheCall()
    {
        using RecordedAzuraCastClient recorded = new([]);
        (MethodInfo Method, object Instance, ParameterInfo Page)[] pages = [.. Parameters(recorded.Client, typeof(AzuraCastPageRequest))];

        string[] late = [.. pages.Where(static page => !RefusesNullAtTheCall(page.Method, page.Instance, page.Page)).Select(static page => $"{page.Method.DeclaringType?.Name}.{page.Method.Name}")];

        Assert.NotEmpty(pages);
        Assert.Empty(late);
    }

    /// <summary>
    /// Tells whether a method refuses a <see langword="null"/> page at the call: <see cref="MethodBase.Invoke(object, object[])"/> then throws, while a refusal at the await arrives in the returned task.
    /// </summary>
    /// <param name="method">The page method.</param>
    /// <param name="instance">The area that has the method.</param>
    /// <param name="page">The parameter of the page.</param>
    private static bool RefusesNullAtTheCall(MethodInfo method, object instance, ParameterInfo page)
    {
        object?[] arguments = [.. method.GetParameters().Select(static parameter => ValidArgument(parameter, Stream.Null))];
        arguments[page.Position] = null;

        return Record.Exception(() => method.Invoke(instance, arguments)) is TargetInvocationException { InnerException: ArgumentNullException refusal } && string.Equals(refusal.ParamName, page.Name, StringComparison.Ordinal);
    }

    private static ServiceProvider CreateProvider()
    {
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCastClientFactory();
        return services.BuildServiceProvider();
    }

    private static IEnumerable<(MethodInfo Method, object Instance, ParameterInfo Parameter)> Parameters(IAzuraCastClient client, Type type)
        => Parameters(client, parameter => parameter.ParameterType == type);

    private static IEnumerable<(MethodInfo Method, object Instance, ParameterInfo Parameter)> Parameters(IAzuraCastClient client, Func<ParameterInfo, bool> isWanted)
        => Areas(client).SelectMany
        (
            area => area.Area.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(static method => !method.IsSpecialName)
                .SelectMany(method => method.GetParameters().Where(isWanted).Select(parameter => (method, area.Instance, parameter)))
        );

    /// <summary>
    /// Walks the areas of the client from its root: the properties of each area whose type is an area, and the station that <see cref="IAzuraCastClient.Station"/> returns.
    /// </summary>
    /// <param name="client">The client.</param>
    private static List<(Type Area, object Instance)> Areas(IAzuraCastClient client)
    {
        List<(Type Area, object Instance)> areas = [];
        Queue<(Type Area, object Instance)> pending = new([(typeof(IAzuraCastClient), client), (typeof(IAzuraCastStation), client.Station(1))]);
        while (pending.TryDequeue(out (Type Area, object Instance) next))
        {
            areas.Add(next);
            foreach (PropertyInfo property in next.Area.GetProperties().Where(static property => property.PropertyType.IsInterface && property.PropertyType.Name.StartsWith("IAzuraCast", StringComparison.Ordinal)))
            {
                pending.Enqueue((property.PropertyType, property.GetValue(next.Instance)!));
            }
        }

        return areas;
    }

    /// <summary>
    /// Gives a parameter a value that the method takes: <see langword="null"/> for a text that may be left out, such as a media type, otherwise a value of its type.
    /// </summary>
    /// <param name="parameter">The parameter.</param>
    /// <param name="content">The stream for a file.</param>
    private static object? ValidArgument(ParameterInfo parameter, Stream content)
        => (parameter.ParameterType == typeof(string) && IsNullable(parameter))
            ? null
            : ValidArgument(parameter.ParameterType, content);

    private static object? ValidArgument(Type type, Stream content)
        => type switch
        {
            _ when type == typeof(long) => 1L,
            _ when type == typeof(string) => "a",
            _ when type == typeof(CancellationToken) => TestContext.Current.CancellationToken,
            _ when type == typeof(AzuraCastStationRef) => AzuraCastStationRef.FromInt64(1),
            _ when type == typeof(Stream) => content,
            _ when type == typeof(IProgress<long>) => null,
            _ when type.IsValueType => Activator.CreateInstance(type),
            _ when type.IsAbstract => ValidArgument(type.Assembly.GetTypes().First(derived => !derived.IsAbstract && derived.IsAssignableTo(type)), content),
            _ when type.GetConstructor(Type.EmptyTypes) is not null => Activator.CreateInstance(type),
            _ => RuntimeHelpers.GetUninitializedObject(type)
        };

    private static async Task<Exception?> CallAsync(MethodInfo method, object instance, ParameterInfo bad, object? value, Stream content)
    {
        object?[] arguments = [.. method.GetParameters().Select(parameter => ValidArgument(parameter, content))];
        arguments[bad.Position] = value;
        Exception? thrown = await Record.ExceptionAsync(async () => await (method.Invoke(instance, arguments) as Task ?? Task.CompletedTask));
        return (thrown is TargetInvocationException { InnerException: Exception inner }) ? inner : thrown;
    }

    private static string Describe(MethodInfo method, ParameterInfo parameter, object? value, Exception? thrown, int resolverCalls)
    {
        string? paramName = (thrown as ArgumentException)?.ParamName;
        return string.Create(CultureInfo.InvariantCulture, $"{method.DeclaringType?.Name}.{method.Name} with {parameter.Name} = '{value}' threw {thrown?.GetType().Name ?? "nothing"} for '{paramName}' after {resolverCalls} calls of the resolver.");
    }
}
