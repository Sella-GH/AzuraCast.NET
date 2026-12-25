using System;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace AzuraCast.Api;

/// <summary>
/// Turns what a setter of <see cref="AzuraCastClientOptions"/> or <see cref="AzuraCastSharedClientOptions"/> or the configuration binder throws into an <see cref="Microsoft.Extensions.Options.OptionsValidationException"/> that names the instance or the shared clients, the option and the configuration path.
/// </summary>
/// <remarks>
/// The library already treats that exception as "the options of this instance are invalid", for the start-up check, the reload of a pipeline and the factory.
/// Only the binder runs under this conversion, because no code of the caller runs there.
/// The delegate of an instance that is set in code runs without it, so its own mistakes keep their type and their stack trace.
/// No message holds the key, because the setter of the key only says that the key is empty or holds a character that a header cannot carry.
/// No message holds a value that the binder could not convert either, because it can carry a host or a password, so the message of the binder only serves to find the option.
/// </remarks>
internal static class AzuraCastOptionFailure
{
    /// <summary>
    /// Binds the options of an instance from configuration and converts the failure of a setter.
    /// </summary>
    /// <param name="name">The name of the instance.</param>
    /// <param name="section">The configuration section that the options are bound from.</param>
    /// <param name="options">The options to set.</param>
    /// <exception cref="Microsoft.Extensions.Options.OptionsValidationException">A setter rejected a value, or the binder could not convert a configuration value.</exception>
    internal static void Bind(string name, IConfigurationSection section, AzuraCastClientOptions options)
        => Convert(() => section.Bind(options), section, $"the instance '{name}'", name, typeof(AzuraCastClientOptions));

    /// <summary>
    /// Binds the options of the shared clients of the host from configuration and converts the failure of a setter.
    /// </summary>
    /// <param name="section">The configuration section that the options are bound from.</param>
    /// <param name="options">The options to set.</param>
    /// <exception cref="Microsoft.Extensions.Options.OptionsValidationException">A setter rejected a value, or the binder could not convert a configuration value.</exception>
    internal static void Bind(IConfigurationSection section, AzuraCastSharedClientOptions options)
        => Convert(() => section.Bind(options), section, "the shared clients", Options.DefaultName, typeof(AzuraCastSharedClientOptions));

    /// <summary>
    /// Tells whether an exception means that the options of an instance are invalid.
    /// </summary>
    /// <param name="exception">The exception that reading the options threw.</param>
    /// <returns><see langword="true"/> when the options of the instance are invalid.</returns>
    /// <remarks>
    /// A setter that the delegate of the instance calls throws an <see cref="System.ArgumentException"/>, and a bound instance throws an <see cref="Microsoft.Extensions.Options.OptionsValidationException"/>.
    /// </remarks>
    internal static bool IsInvalidInstance(Exception exception)
        => exception is OptionsValidationException or ArgumentException;

    /// <summary>
    /// Gets the message of an exception without the parameter suffix and the value that the framework appends.
    /// </summary>
    /// <param name="exception">The exception.</param>
    /// <returns>The reason.</returns>
    internal static string GetReason(ArgumentException exception)
    {
        string suffix = $" (Parameter '{exception.ParamName}')";
        int end = exception.Message.IndexOf(suffix, StringComparison.Ordinal);
        return (end is >= 0) ? exception.Message[..end] : exception.Message;
    }

    private static void Convert(Action bind, IConfigurationSection section, string owner, string optionsName, Type optionsType)
    {
        try
        {
            bind();
        }
        catch (ArgumentException exception)
        {
            string option = exception.ParamName ?? "options";
            string path = ConfigurationPath.Combine(section.Path, option);
            throw new OptionsValidationException(optionsName, optionsType, [$"The option {option} of {owner} at '{path}' is invalid: {GetReason(exception)}"]);
        }
        catch (InvalidOperationException exception)
        {
            string? path = FindNamedPath(section, exception.Message);
            string subject = (path is null)
                ? $"The configuration section '{section.Path}' of {owner}"
                : $"The option {ConfigurationPath.GetSectionKey(path)} of {owner} at '{path}'";

            throw new OptionsValidationException(optionsName, optionsType, [$"{subject} is invalid: the value cannot be converted to the type of the option."]);
        }
    }

    private static string? FindNamedPath(IConfigurationSection section, string message)
    {
        // The binder writes the name of the property, and the provider may give the key in another case.
        foreach ((string path, _) in section.AsEnumerable())
        {
            if (message.Contains($"'{path}'", StringComparison.OrdinalIgnoreCase))
                return path;
        }

        return null;
    }
}
