// Licensed to the Escendit GmbH under one or more agreements.
// The Escendit GmbH licenses this file to you under the Apache License 2.0.

namespace Microsoft.Extensions.Hosting;

using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

/// <summary>
/// Represents the validated ADO.NET connection settings used to configure an Orleans provider.
/// </summary>
[SuppressMessage("Performance", "CA1812", Justification = "Instantiated by the options infrastructure.")]
internal sealed class AdoNetConnectionOptions
{
    /// <summary>
    /// Gets or sets the name of the connection string in the <c>ConnectionStrings</c> configuration section.
    /// </summary>
    /// <value>The connection string name.</value>
    [Required(AllowEmptyStrings = false)]
    public string ConnectionStringName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the resolved connection string value.
    /// </summary>
    /// <value>The connection string, or <see langword="null"/> if it is not configured.</value>
    /// <remarks>
    /// Presence and format are validated by <see cref="AdoNetConnectionOptionsValidator"/>,
    /// so that the error message can reference the configured connection string name.
    /// </remarks>
    public string? ConnectionString { get; set; }

    /// <summary>
    /// Gets or sets the ADO.NET provider invariant name (e.g. <c>Npgsql</c>).
    /// </summary>
    /// <value>The provider invariant name.</value>
    [Required(AllowEmptyStrings = false)]
    public string Invariant { get; set; } = string.Empty;
}
