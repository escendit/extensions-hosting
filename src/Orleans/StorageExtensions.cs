// Licensed to the Escendit GmbH under one or more agreements.
// The Escendit GmbH licenses this file to you under the Apache License 2.0.

namespace Microsoft.Extensions.Hosting;

using Configuration;
using Orleans.Configuration;
using Orleans.Providers;

/// <summary>
/// Provides extension methods for configuring storage services in a host application builder.
/// </summary>
public static class StorageExtensions
{
    /// <summary>
    /// Contains extension methods for configuring ADO.NET-based persistence and grain storage for Orleans in a host application builder.
    /// </summary>
    extension(HostApplicationBuilder builder)
    {
        /// <summary>
        /// Configures ADO.NET-based persistence as the default grain storage provider for Orleans in the host application builder.
        /// </summary>
        /// <param name="connectionStringName">
        /// The name of the connection string in the configuration to use for ADO.NET persistence. Defaults to "Storage:AdoNet".
        /// </param>
        /// <param name="connectionStringInvariant">
        /// The database provider invariant name to use. Defaults to "Npgsql".
        /// </param>
        /// <returns>
        /// The modified <see cref="HostApplicationBuilder"/> instance.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown if any of the arguments is null.
        /// </exception>
        /// <remarks>
        /// The connection settings are validated when the host starts. An <see cref="Options.OptionsValidationException"/>
        /// is thrown if the connection string is missing, empty or malformed.
        /// </remarks>
        public HostApplicationBuilder AddAdoNetStorageAsDefault(
            string connectionStringName = StorageConnectionAdoNetStringName,
            string connectionStringInvariant = StorageInvariantName)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(connectionStringName);
            ArgumentNullException.ThrowIfNull(connectionStringInvariant);
            var optionsName = GetStorageOptionsName(ProviderConstants.DEFAULT_STORAGE_PROVIDER_NAME);
            builder.AddAdoNetConnectionOptions(optionsName, connectionStringName, connectionStringInvariant);
            return builder
                .UseOrleans(
                    siloBuilder => siloBuilder
                        .AddAdoNetGrainStorageAsDefault(
                            optionsBuilder => optionsBuilder
                                .ConfigureFromAdoNetConnection(optionsName, ConfigureStorage)));
        }

        /// <summary>
        /// Configures ADO.NET-based persistence for Orleans by adding a specified storage provider.
        /// </summary>
        /// <param name="name">
        /// The name of the storage provider.
        /// </param>
        /// <param name="connectionStringName">
        /// The name of the connection string in the configuration to use for ADO.NET persistence. Defaults to "Storage:AdoNet".
        /// </param>
        /// <param name="connectionStringInvariant">
        /// The database provider invariant name to use. Defaults to "Npgsql".
        /// </param>
        /// <returns>
        /// The modified <see cref="HostApplicationBuilder"/> instance.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown if any of the arguments is null.
        /// </exception>
        /// <remarks>
        /// The connection settings are validated when the host starts. An <see cref="Options.OptionsValidationException"/>
        /// is thrown if the connection string is missing, empty or malformed.
        /// </remarks>
        public HostApplicationBuilder AddAdoNetStorage(
            string name,
            string connectionStringName = StorageConnectionAdoNetStringName,
            string connectionStringInvariant = StorageInvariantName)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(name);
            ArgumentNullException.ThrowIfNull(connectionStringName);
            ArgumentNullException.ThrowIfNull(connectionStringInvariant);

            var optionsName = GetStorageOptionsName(name);
            builder.AddAdoNetConnectionOptions(optionsName, connectionStringName, connectionStringInvariant);
            builder
                .UseOrleans(
                    siloBuilder => siloBuilder
                        .AddAdoNetGrainStorage(
                            name,
                            optionsBuilder => optionsBuilder
                                .ConfigureFromAdoNetConnection(optionsName, ConfigureStorage)));

            return builder;
        }
    }

    private const string StorageInvariantName = "Npgsql";
    private const string StorageConnectionAdoNetStringName = "Storage:AdoNet";

    private static string GetStorageOptionsName(string name) => $"Orleans:Storage:{name}";

    private static void ConfigureStorage(AdoNetGrainStorageOptions options, AdoNetConnectionOptions connection)
    {
        options.ConnectionString = connection.ConnectionString;
        options.Invariant = connection.Invariant;
    }
}
