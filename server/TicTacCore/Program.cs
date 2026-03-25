using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using TicTacCore.Options;
using TicTacCore.WebSocket.Handlers.Incoming;
using TicTacToeServer.Game;
using TicTacToeServer.WebSocket;
using TicTacToeServer.WebSocket.Handlers;
using TicTacToeServer.WebSocket.Handlers.Incoming;
using TicTacToeServer.WebSocket.Utilities;

ConsoleColor currentColour = Console.ForegroundColor;
Console.ForegroundColor = ConsoleColor.DarkRed;
Console.BackgroundColor = ConsoleColor.White;
Console.Clear();
Console.WriteLine( @"  _______ _   _______      _______         " );
Console.WriteLine( @" |__   __(_) |__   __|    |__   __|        " );
Console.WriteLine( @"    | |   _  ___| | __ _  ___| | ___   ___ " );
Console.WriteLine( @"    | |  | |/ __| |/ _` |/ __| |/ _ \ / _ \" );
Console.WriteLine( @"    | |  | | (__| | (_| | (__| | (_) |  __/" );
Console.WriteLine( @"    |_|  |_|\___|_|\__,_|\___|_|\___/ \___|" );
Console.WriteLine( "\n > TicTacToe Server by Ellis <\n\n" );
Console.ForegroundColor = currentColour;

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

await builder.Build().RunAsync();
