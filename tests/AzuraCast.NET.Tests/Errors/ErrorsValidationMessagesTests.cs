using System.Collections.Generic;

using AzuraCast.Api.Errors;

using Xunit;

namespace AzuraCast.NET.Tests.Errors;

/// <summary>
/// The field messages that are read from the message of a validation error.
/// </summary>
public sealed class ErrorsValidationMessagesTests
{
    [Theory]
    [InlineData("Object(App\\Entity\\Station).name:\n    This value should not be blank. (code c1051bb4-d103-4f74-8988-acbcafc7fdc3)\nObject(App\\Entity\\Station).short_name:\n    This value should not be blank. (code c1051bb4-d103-4f74-8988-acbcafc7fdc3)\n", "name=This value should not be blank.|short_name=This value should not be blank.")]
    [InlineData("Object(App\\Entity\\Station).name:\r\n    Too short. (code a)\r\n    Not unique. (code b)\r\n", "name=Too short.|name=Not unique.")]
    [InlineData("Object(App\\Entity\\User).address.street:\n    Missing.\n", "address.street=Missing.")]
    [InlineData("name:\n    Missing. (code x)", "name=Missing.")]
    [InlineData("", "")]
    [InlineData("Error: File size of 1 exceeds the limit.", "")]
    [InlineData("    indented text without a field", "")]
    [InlineData("Object(App\\Entity\\Station):\n    Class level problem.\n", "")]
    [InlineData("Object(broken", "")]
    [InlineData("The following errors occurred:\n    This value should not be blank.\n", "")]
    [InlineData("Object(App\\Entity\\Station).first name:\n    Missing.\n", "")]
    [InlineData("items[0].name:\n    Missing.\n", "items[0].name=Missing.")]
    public void TheFieldMessagesAreReadFromTheMessage(string message, string expected)
    {
        IReadOnlyDictionary<string, IReadOnlyList<string>> fields = AzuraCastValidationMessages.Parse(message);

        List<string> flattened = [];
        foreach (KeyValuePair<string, IReadOnlyList<string>> field in fields)
        {
            foreach (string fieldMessage in field.Value)
            {
                flattened.Add($"{field.Key}={fieldMessage}");
            }
        }

        Assert.Equal(expected, string.Join('|', flattened));
    }
}
