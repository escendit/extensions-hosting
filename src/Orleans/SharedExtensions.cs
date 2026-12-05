// Licensed to the Escendit GmbH under one or more agreements.
// The Escendit GmbH licenses this file to you under the Apache License 2.0.

namespace Microsoft.Extensions.Hosting;

using Configuration;
using DependencyInjection;
using DependencyInjection.Extensions;
using Options;

/// <summary>
/// Provides extension methods shared across the application for configuration and hosting purposes.
/// This static class contains utility methods that help enhance the functionality of
/// the Microsoft.Extensions.Hosting namespace by extending its components.
/// </summary>
internal static class SharedExtensions
{
    extension(HostApplicationBuilder builder)
    {
        internal string GetConnectionStringValue(string connectionStringName)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(connectionStringName);

            var configurationSection = builder
                .Configuration
                .GetRequiredSection("ConnectionStrings")
                .GetSection(connectionStringName);

            if (!configurationSection.Exists() || configurationSection.Value is null)
            {
                throw new InvalidOperationException($"Connection string with name {connectionStringName} is empty or invalid in configuration.");
            }

            return configurationSection.Get<string>()!;
        }

        /// <summary>
        /// Registers named, validated <see cref="AdoNetConnectionOptions"/> for an Orleans ADO.NET provider.
        /// The options are validated using data annotations and <see cref="AdoNetConnectionOptionsValidator"/>
        /// when the host starts.
        /// </summary>
        /// <param name="optionsName">The name of the options instance.</param>
        /// <param name="connectionStringName">The name of the connection string in the <c>ConnectionStrings</c> section.</param>
        /// <param name="connectionStringInvariant">The ADO.NET provider invariant name.</param>
        internal void AddAdoNetConnectionOptions(
            string optionsName,
            string connectionStringName,
            string connectionStringInvariant)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(optionsName);
            ArgumentNullException.ThrowIfNull(connectionStringName);
            ArgumentNullException.ThrowIfNull(connectionStringInvariant);

            builder.Services.TryAddEnumerable(
                ServiceDescriptor.Singleton<IValidateOptions<AdoNetConnectionOptions>, AdoNetConnectionOptionsValidator>());

            builder.Services
                .AddOptions<AdoNetConnectionOptions>(optionsName)
                .Configure<IConfiguration>((options, configuration) =>
                {
                    options.ConnectionStringName = connectionStringName;
                    options.ConnectionString = configuration.GetConnectionString(connectionStringName);
                    options.Invariant = connectionStringInvariant;
                })
                .ValidateDataAnnotations()
                .ValidateOnStart();
        }
    }

    /// <summary>
    /// Configures Orleans provider options from the validated <see cref="AdoNetConnectionOptions"/> with the given name.
    /// </summary>
    /// <typeparam name="TOptions">The Orleans provider options type.</typeparam>
    /// <param name="optionsBuilder">The Orleans provider options builder.</param>
    /// <param name="optionsName">The name of the <see cref="AdoNetConnectionOptions"/> instance.</param>
    /// <param name="configure">Applies the connection settings to the Orleans provider options.</param>
    internal static void ConfigureFromAdoNetConnection<TOptions>(
        this OptionsBuilder<TOptions> optionsBuilder,
        string optionsName,
        Action<TOptions, AdoNetConnectionOptions> configure)
        where TOptions : class
    {
        ArgumentNullException.ThrowIfNull(optionsBuilder);
        ArgumentNullException.ThrowIfNull(optionsName);
        ArgumentNullException.ThrowIfNull(configure);

        optionsBuilder.Configure<IOptionsMonitor<AdoNetConnectionOptions>>(
            (options, monitor) => configure(options, monitor.Get(optionsName)));
    }
}
