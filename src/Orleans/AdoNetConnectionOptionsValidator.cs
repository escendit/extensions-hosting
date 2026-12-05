// Licensed to the Escendit GmbH under one or more agreements.
// The Escendit GmbH licenses this file to you under the Apache License 2.0.

namespace Microsoft.Extensions.Hosting;

using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using Options;

/// <summary>
/// Performs connection string specific validation of <see cref="AdoNetConnectionOptions"/>
/// that cannot be expressed through data annotations.
/// </summary>
[SuppressMessage("Performance", "CA1812", Justification = "Instantiated by the dependency injection container.")]
internal sealed class AdoNetConnectionOptionsValidator : IValidateOptions<AdoNetConnectionOptions>
{
    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, AdoNetConnectionOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (string.IsNullOrWhiteSpace(options.ConnectionString))
        {
            return ValidateOptionsResult.Fail(
                $"Connection string with name '{options.ConnectionStringName}' for '{name}' is missing or empty in the 'ConnectionStrings' configuration section.");
        }

        try
        {
            _ = new DbConnectionStringBuilder { ConnectionString = options.ConnectionString };
        }
        catch (ArgumentException)
        {
            // The exception message is intentionally not included, as it may contain parts of the connection string.
            return ValidateOptionsResult.Fail(
                $"Connection string with name '{options.ConnectionStringName}' for '{name}' is not a well-formed ADO.NET connection string.");
        }

        return ValidateOptionsResult.Success;
    }
}
