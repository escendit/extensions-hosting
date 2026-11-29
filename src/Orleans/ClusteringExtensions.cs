// Licensed to the Escendit GmbH under one or more agreements.
// The Escendit GmbH licenses this file to you under the Apache License 2.0.

namespace Microsoft.Extensions.Hosting;

using System.ComponentModel.DataAnnotations;
using Configuration;

/// <summary>
/// Provides extension methods for configuring clustering options
/// in a Microsoft.Extensions.Hosting environment.
/// </summary>
public static class ClusteringExtensions
{
    /// <summary>
    /// Contains extension methods for configuring clustering features
    /// within the Orleans hosting environment.
    /// </summary>
    extension(HostApplicationBuilder builder)
    {
        /// <summary>
        /// Configures ADO.NET server clustering for Orleans in the host application builder.
        /// </summary>
        /// <param name="connectionStringName">
        /// The name of the connection string in the configuration to use for ADO.NET clustering. Defaults to "Clustering:AdoNet".
        /// </param>
        /// <param name="connectionStringInvariant">
        /// The invariant name of the database provider to use for ADO.NET clustering. Defaults to "Npgsql".
        /// </param>
        /// <returns>
        /// The modified <see cref="HostApplicationBuilder"/> instance.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown if the <paramref name="connectionStringName"/> or <paramref name="connectionStringInvariant"/> is null.
        /// </exception>
        /// <remarks>
        /// The connection settings are validated when the host starts. An <see cref="Options.OptionsValidationException"/>
        /// is thrown if the connection string is missing, empty or malformed.
        /// </remarks>
        public HostApplicationBuilder AddAdoNetServerClustering(
            string connectionStringName = ClusterConnectionAdoNetStringName,
            string connectionStringInvariant = ClusterInvariantName)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(connectionStringName);
            ArgumentNullException.ThrowIfNull(connectionStringInvariant);
            builder.AddAdoNetConnectionOptions(ServerClusteringOptionsName, connectionStringName, connectionStringInvariant);
            builder
                .UseOrleans(
                    siloBuilder => siloBuilder
                        .UseAdoNetClustering(
                            optionsBuilder => optionsBuilder
                                .ConfigureFromAdoNetConnection(
                                    ServerClusteringOptionsName,
                                    (options, connection) =>
                                    {
                                        options.ConnectionString = connection.ConnectionString;
                                        options.Invariant = connection.Invariant;
                                    })));
            return builder;
        }

        /// <summary>
        /// Configures ADO.NET client clustering for Orleans in the host application builder.
        /// </summary>
        /// <param name="connectionStringName">
        /// The name of the connection string in the configuration to use for ADO.NET clustering. Defaults to "Clustering:AdoNet".
        /// </param>
        /// <param name="connectionStringInvariant">
        /// The invariant name of the database provider to use for ADO.NET clustering. Defaults to "Npgsql".
        /// </param>
        /// <returns>
        /// The modified <see cref="HostApplicationBuilder"/> instance.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown if the <paramref name="connectionStringName"/> or <paramref name="connectionStringInvariant"/> is null.
        /// </exception>
        /// <remarks>
        /// The connection settings are validated when the host starts. An <see cref="Options.OptionsValidationException"/>
        /// is thrown if the connection string is missing, empty or malformed.
        /// </remarks>
        public HostApplicationBuilder AddAdoNetClientClustering(
            string connectionStringName = ClusterConnectionAdoNetStringName,
            string connectionStringInvariant = ClusterInvariantName)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(connectionStringName);
            ArgumentNullException.ThrowIfNull(connectionStringInvariant);

            builder.AddAdoNetConnectionOptions(ClientClusteringOptionsName, connectionStringName, connectionStringInvariant);
            builder
                .UseOrleansClient(clientBuilder => clientBuilder
                    .UseAdoNetClustering(
                        optionsBuilder => optionsBuilder
                            .ConfigureFromAdoNetConnection(
                                ClientClusteringOptionsName,
                                (options, connection) =>
                                {
                                    options.ConnectionString = connection.ConnectionString;
                                    options.Invariant = connection.Invariant;
                                })));
            return builder;
        }

        /// <summary>
        /// Configures Redis server clustering for Orleans in the host application builder.
        /// </summary>
        /// <param name="connectionStringName">
        /// The name of the connection string in the configuration to use for Redis clustering. Defaults to "Clustering:Redis".
        /// </param>
        /// <returns>
        /// The modified <see cref="HostApplicationBuilder"/> instance.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown if the <paramref name="connectionStringName"/> is null.
        /// </exception>
        public HostApplicationBuilder AddRedisServerClustering(
            string connectionStringName = ClusterConnectionRedisStringName)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(connectionStringName);

            builder
                .UseOrleans(
                    siloBuilder => siloBuilder
                        .UseRedisClustering(builder.GetConnectionStringValue(connectionStringName)));
            return builder;
        }

        /// <summary>
        /// Configures Redis clustering for Orleans in the host application builder.
        /// </summary>
        /// <param name="connectionStringName">
        /// The name of the connection string in the configuration to use for Redis clustering. Defaults to "Clustering:Redis".
        /// </param>
        /// <returns>
        /// The modified <see cref="HostApplicationBuilder"/> instance.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the builder or connection string name is null.
        /// </exception>
        /// <exception cref="ValidationException">
        /// Thrown when the specified connection string is not found in the configuration.
        /// </exception>
        public HostApplicationBuilder AddRedisClientClustering(
            string connectionStringName = ClusterConnectionRedisStringName)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(connectionStringName);

            builder
                .UseOrleansClient(clientBuilder => clientBuilder
                    .UseRedisClustering(builder.GetConnectionStringValue(connectionStringName)));
            return builder;
        }
    }

    private const string ClusterInvariantName = "Npgsql";
    private const string ClusterConnectionAdoNetStringName = "Clustering:AdoNet";
    private const string ClusterConnectionRedisStringName = "Clustering:Redis";
    private const string ServerClusteringOptionsName = "Orleans:Clustering:Server";
    private const string ClientClusteringOptionsName = "Orleans:Clustering:Client";
}
