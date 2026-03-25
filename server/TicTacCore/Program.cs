using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TicTacCore.Options;
using TicTacCore.WebSocket.Handlers.Incoming;
using TicTacToeServer.Game;
using TicTacToeServer.WebSocket;
using TicTacToeServer.WebSocket.Handlers;
using TicTacToeServer.WebSocket.Handlers.Incoming;
using TicTacToeServer.WebSocket.Utilities;

IHostBuilder builder = Host.CreateDefaultBuilder( args );

builder.ConfigureServices( ( ctx, services ) => {
    services.AddOptions<ServerOptions>()
        .Bind( ctx.Configuration.GetSection( nameof( ServerOptions ) ) );

    services.AddHostedService<WebSocketManager>();
    services.AddSingleton<GameManager>();
    services.AddSingleton<WebSocketClientManager>();
    services.AddSingleton<WebSocketHandlerManager>();

    services.AddSingleton<IncomingEvent, JoinGameHandler>();
    services.AddSingleton<IncomingEvent, ModifyBoxHandler>();
    services.AddSingleton<IncomingEvent, ModifyNicknameHandler>();
    services.AddSingleton<IncomingEvent, NewGameHandler>();
    services.AddSingleton<IncomingEvent, SendMessageHandler>();
    services.AddSingleton<IncomingEvent, PingHandler>();
} );
