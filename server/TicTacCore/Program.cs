using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TicTacCore.Options;
using TicTacToeServer.Game;
using TicTacToeServer.WebSocket;

IHostBuilder builder = Host.CreateDefaultBuilder( args );

builder.ConfigureServices( ( ctx, services ) => {
    services.AddOptions<ServerOptions>()
        .Bind( ctx.Configuration.GetSection( nameof( ServerOptions ) ) );

    services.AddHostedService<WebSocketManager>();
    services.AddSingleton<GameManager>();
} );
