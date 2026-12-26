using System.Text;

using Hlibz.Stack.Application.Auth;
using Hlibz.Stack.Application.ReadRepositories;
using Hlibz.Stack.Application.UseCases.TodoLists.ImportTodoList;
using Hlibz.Stack.Infrastructure.Auth;
using Hlibz.Stack.Infrastructure.Database;
using Hlibz.Stack.Infrastructure.Import;
using Hlibz.Stack.Infrastructure.Repositories;
using Hlibz.UseCases;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Hlibz.Stack.Infrastructure;

/// <summary>Registers the database, the repositories and the access token issuer.</summary>
public static class StackInfrastructureModule
{
    /// <summary>
    /// Registers the SQLite database (connection string <c>Stack</c>), the repositories the use
    /// cases load and read through, the HTTP source imports fetch from (section <c>Import</c>), the use case filter that answers a save whose rows changed
    /// meanwhile with <see cref="Hlibz.Results.ConcurrencyConflict"/>, and
    /// <see cref="IAccessTokenIssuer"/> (section <c>Auth:Jwt</c>, checked at startup). Call it
    /// after <see cref="Application.StackApplicationModule.AddStackApplication"/>, so that filter
    /// runs inside the authorization filter.
    /// </summary>
    /// <param name="services">The services.</param>
    /// <param name="configuration">The host's configuration.</param>
    /// <returns><paramref name="services"/>, for chaining.</returns>
    public static IServiceCollection AddStackInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("Stack")
            ?? throw new InvalidOperationException("Set the connection string 'Stack'.");

        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<TimestampInterceptor>();
        services.AddDbContext<StackDbContext>((provider, options) =>
            ((DbContextOptionsBuilder<StackDbContext>)options)
                .UseStackSqlite(connectionString)
                .AddInterceptors(provider.GetRequiredService<TimestampInterceptor>()));
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<StackDbContext>());
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITodoListRepository, TodoListRepository>();
        services.AddScoped<IShareLinkRepository, ShareLinkRepository>();
        services.AddScoped<IUserReadRepository, UserReadRepository>();
        services.AddScoped<ITodoListReadRepository, TodoListReadRepository>();
        services.AddScoped<IShareLinkReadRepository, ShareLinkReadRepository>();

        // A save that found its rows changed (an update or delete matched no row, because someone
        // deleted it meanwhile) is the ambient ConcurrencyConflict. EF Core stays here: the
        // handlers only call IUnitOfWork.SaveChangesAsync.
        services.AddConcurrencyConflictFilter(static exception => exception is DbUpdateConcurrencyException);

        // Imports fetch from the allowed hosts only (Import:AllowedHosts), and never follow a
        // redirect, which could lead anywhere; the source applies Import:Timeout itself.
        services.AddOptions<ImportOptions>().BindConfiguration(ImportOptions.SectionName);
        services.AddHttpClient<IChecklistSource, HttpChecklistSource>(HttpChecklistSource.ClientName)
            .ConfigureHttpClient(client => client.Timeout = Timeout.InfiniteTimeSpan)
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { AllowAutoRedirect = false });

        services.AddOptions<SeedOptions>().BindConfiguration(SeedOptions.SectionName);
        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .Validate(
                jwt => Encoding.UTF8.GetByteCount(jwt.SigningKey) >= 32,
                $"Set {JwtOptions.SectionName}:SigningKey to a secret of at least 32 bytes.")
            .ValidateOnStart();
        services.AddSingleton<IAccessTokenIssuer, JwtAccessTokenIssuer>();
        return services;
    }
}
