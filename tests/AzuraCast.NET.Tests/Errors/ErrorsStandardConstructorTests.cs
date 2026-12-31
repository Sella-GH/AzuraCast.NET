using System;
using System.Collections.Generic;
using System.Linq;

using AzuraCast.Api.Errors;

using Xunit;

namespace AzuraCast.NET.Tests.Errors;

/// <summary>
/// The standard constructors with a message that every public exception of the tree has.
/// </summary>
public sealed class ErrorsStandardConstructorTests
{
    private static readonly ErrorsStandardConstructors[] All =
    [
        new(nameof(AzuraCastException), static message => new AzuraCastException(message), static (message, inner) => new AzuraCastException(message, inner)),
        new(nameof(AzuraCastApiException), static message => new AzuraCastApiException(message), static (message, inner) => new AzuraCastApiException(message, inner)),
        new(nameof(AzuraCastAuthenticationException), static message => new AzuraCastAuthenticationException(message), static (message, inner) => new AzuraCastAuthenticationException(message, inner)),
        new(nameof(AzuraCastConnectionException), static message => new AzuraCastConnectionException(message), static (message, inner) => new AzuraCastConnectionException(message, inner)),
        new(nameof(AzuraCastLiveDisconnectedException), static message => new AzuraCastLiveDisconnectedException(message), static (message, inner) => new AzuraCastLiveDisconnectedException(message, inner)),
        new(nameof(AzuraCastNotFoundException), static message => new AzuraCastNotFoundException(message), static (message, inner) => new AzuraCastNotFoundException(message, inner)),
        new(nameof(AzuraCastPermissionDeniedException), static message => new AzuraCastPermissionDeniedException(message), static (message, inner) => new AzuraCastPermissionDeniedException(message, inner)),
        new(nameof(AzuraCastRateLimitException), static message => new AzuraCastRateLimitException(message), static (message, inner) => new AzuraCastRateLimitException(message, inner)),
        new(nameof(AzuraCastResponseFormatException), static message => new AzuraCastResponseFormatException(message), static (message, inner) => new AzuraCastResponseFormatException(message, inner)),
        new(nameof(AzuraCastServerException), static message => new AzuraCastServerException(message), static (message, inner) => new AzuraCastServerException(message, inner)),
        new(nameof(AzuraCastStationUnsupportedException), static message => new AzuraCastStationUnsupportedException(message), static (message, inner) => new AzuraCastStationUnsupportedException(message, inner)),
        new(nameof(AzuraCastTransportException), static message => new AzuraCastTransportException(message), static (message, inner) => new AzuraCastTransportException(message, inner)),
        new(nameof(AzuraCastValidationException), static message => new AzuraCastValidationException(message), static (message, inner) => new AzuraCastValidationException(message, inner))
    ];

    [Fact]
    public void TheConstructorWithAMessageKeepsTheMessage()
    {
        Assert.All(All, static constructors =>
        {
            AzuraCastException exception = constructors.WithMessage("It failed.");

            Assert.True(string.Equals(exception.Message, "It failed.", StringComparison.Ordinal), constructors.Name);
            Assert.Null(exception.InnerException);
        });
    }

    [Fact]
    public void TheConstructorWithAMessageAndAnInnerExceptionKeepsBoth()
    {
        InvalidOperationException inner = new("Inner.");

        Assert.All(All, constructors =>
        {
            AzuraCastException exception = constructors.WithInner("It failed.", inner);

            Assert.True(string.Equals(exception.Message, "It failed.", StringComparison.Ordinal), constructors.Name);
            Assert.Same(inner, exception.InnerException);
            Assert.Null(constructors.WithInner("It failed.", null).InnerException);
        });
    }

    [Fact]
    public void EveryExceptionOfTheTreeIsCoveredHere()
    {
        HashSet<string> covered = All.Select(static constructors => constructors.Name).ToHashSet(StringComparer.Ordinal);

        IEnumerable<Type> exported = typeof(AzuraCastException).Assembly.GetExportedTypes().Where(static type => typeof(AzuraCastException).IsAssignableFrom(type));

        Assert.All(exported, type => Assert.Contains(type.Name, covered));
    }
}
