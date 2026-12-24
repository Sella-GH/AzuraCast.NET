using System;
using System.Collections.Generic;
using System.Linq;

using AzuraCast.Api.Errors;

using Xunit;

namespace AzuraCast.NET.Tests.Errors;

/// <summary>
/// The three standard constructors that every public exception of the tree has.
/// </summary>
public sealed class ErrorsStandardConstructorTests
{
    private static readonly ErrorsStandardConstructors[] All =
    [
        new(nameof(AzuraCastException), static () => new AzuraCastException(), static message => new AzuraCastException(message), static (message, inner) => new AzuraCastException(message, inner)),
        new(nameof(AzuraCastApiException), static () => new AzuraCastApiException(), static message => new AzuraCastApiException(message), static (message, inner) => new AzuraCastApiException(message, inner)),
        new(nameof(AzuraCastAuthenticationException), static () => new AzuraCastAuthenticationException(), static message => new AzuraCastAuthenticationException(message), static (message, inner) => new AzuraCastAuthenticationException(message, inner)),
        new(nameof(AzuraCastConnectionException), static () => new AzuraCastConnectionException(), static message => new AzuraCastConnectionException(message), static (message, inner) => new AzuraCastConnectionException(message, inner)),
        new(nameof(AzuraCastLiveDisconnectedException), static () => new AzuraCastLiveDisconnectedException(), static message => new AzuraCastLiveDisconnectedException(message), static (message, inner) => new AzuraCastLiveDisconnectedException(message, inner)),
        new(nameof(AzuraCastNotFoundException), static () => new AzuraCastNotFoundException(), static message => new AzuraCastNotFoundException(message), static (message, inner) => new AzuraCastNotFoundException(message, inner)),
        new(nameof(AzuraCastPermissionDeniedException), static () => new AzuraCastPermissionDeniedException(), static message => new AzuraCastPermissionDeniedException(message), static (message, inner) => new AzuraCastPermissionDeniedException(message, inner)),
        new(nameof(AzuraCastRateLimitException), static () => new AzuraCastRateLimitException(), static message => new AzuraCastRateLimitException(message), static (message, inner) => new AzuraCastRateLimitException(message, inner)),
        new(nameof(AzuraCastResponseFormatException), static () => new AzuraCastResponseFormatException(), static message => new AzuraCastResponseFormatException(message), static (message, inner) => new AzuraCastResponseFormatException(message, inner)),
        new(nameof(AzuraCastServerException), static () => new AzuraCastServerException(), static message => new AzuraCastServerException(message), static (message, inner) => new AzuraCastServerException(message, inner)),
        new(nameof(AzuraCastStationUnsupportedException), static () => new AzuraCastStationUnsupportedException(), static message => new AzuraCastStationUnsupportedException(message), static (message, inner) => new AzuraCastStationUnsupportedException(message, inner)),
        new(nameof(AzuraCastTransportException), static () => new AzuraCastTransportException(), static message => new AzuraCastTransportException(message), static (message, inner) => new AzuraCastTransportException(message, inner)),
        new(nameof(AzuraCastValidationException), static () => new AzuraCastValidationException(), static message => new AzuraCastValidationException(message), static (message, inner) => new AzuraCastValidationException(message, inner))
    ];

    [Fact]
    public void TheConstructorWithoutArgumentsCreatesAnExceptionWithTheTypesOwnDefaults()
    {
        foreach (ErrorsStandardConstructors constructors in All)
        {
            AzuraCastException exception = constructors.Empty();

            Assert.True(string.Equals(exception.GetType().Name, constructors.Name, StringComparison.Ordinal), constructors.Name);
            Assert.NotNull(exception.Message);
            Assert.Null(exception.InnerException);
            Assert.Null(exception.Method);
            Assert.Null(exception.RequestPath);
            Assert.Null(exception.StatusCode);
            Assert.Empty(exception.ExtraData);
        }
    }

    [Fact]
    public void TheConstructorWithAMessageKeepsTheMessage()
    {
        foreach (ErrorsStandardConstructors constructors in All)
        {
            AzuraCastException exception = constructors.WithMessage("It failed.");

            Assert.True(string.Equals(exception.Message, "It failed.", StringComparison.Ordinal), constructors.Name);
            Assert.Null(exception.InnerException);
        }
    }

    [Fact]
    public void TheConstructorWithAMessageAndAnInnerExceptionKeepsBoth()
    {
        InvalidOperationException inner = new("Inner.");

        foreach (ErrorsStandardConstructors constructors in All)
        {
            AzuraCastException exception = constructors.WithInner("It failed.", inner);

            Assert.True(string.Equals(exception.Message, "It failed.", StringComparison.Ordinal), constructors.Name);
            Assert.Same(inner, exception.InnerException);
            Assert.Null(constructors.WithInner("It failed.", null).InnerException);
        }
    }

    [Fact]
    public void EveryExceptionOfTheTreeIsCoveredHere()
    {
        HashSet<string> covered = [with(StringComparer.Ordinal)];
        foreach (ErrorsStandardConstructors constructors in All)
        {
            covered.Add(constructors.Name);
        }

        foreach (Type type in typeof(AzuraCastException).Assembly.GetExportedTypes().Where(static type => typeof(AzuraCastException).IsAssignableFrom(type)))
        {
            Assert.Contains(type.Name, covered);
        }
    }
}
