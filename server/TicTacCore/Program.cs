using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TicTacCore.Options;

IHostBuilder builder = Host.CreateDefaultBuilder( args );

builder.ConfigureServices( ( ctx, services ) => {
    services.AddOptions<ServerOptions>()
        .Bind( ctx.Configuration.GetSection( nameof( ServerOptions ) ) );
} );
