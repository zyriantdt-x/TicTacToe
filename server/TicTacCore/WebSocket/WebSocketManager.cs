using Fleck;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using TicTacCore.Options;
using TicTacToeServer.Game;
using TicTacToeServer.WebSocket.Handlers;
using TicTacToeServer.WebSocket.Handlers.Outgoing;
using TicTacToeServer.WebSocket.Utilities;

namespace TicTacToeServer.WebSocket;

internal class WebSocketManager : IHostedService {
    private readonly ILogger<WebSocketManager> logger;
    private readonly IWebSocketServer server;
    private readonly WebSocketClientManager client_manager;
    private readonly WebSocketHandlerManager handler_manager;
    private readonly GameManager game_manager;

    public WebSocketManager( ILogger<WebSocketManager> logger,
                             WebSocketClientManager client_manager,
                             WebSocketHandlerManager handler_manager,
                             GameManager game_manager,
                             IOptions<ServerOptions> options ) {
        this.logger = logger;
        this.client_manager = client_manager;
        this.handler_manager = handler_manager;
        this.game_manager = game_manager;
        this.server = new WebSocketServer( $"ws://{options.Value.Host}:{options.Value.Port}" );
        FleckLog.Level = Fleck.LogLevel.Info;
    }

    public Task StartAsync( CancellationToken cancellationToken ) {
        this.server.Start( socket => {
            socket.OnOpen = () => {
                string Uuid = Guid.NewGuid().ToString();
                this.logger.LogInformation( $"Connection created -> {socket.ConnectionInfo.ClientIpAddress} ({Uuid})" );
                WebSocketClient socketClient = new( Uuid, socket );
                this.client_manager.RegisterSocketClient( socketClient );
                socketClient.Send( new HeyHandler( Uuid ) );
            };

            socket.OnClose = () => {
                WebSocketClient socket_client = this.client_manager.GetWebSocketClient( socket ) ?? throw new Exception("Attempt to close an already closed socket");

                if( socket_client.Game is not null ) {
                    this.game_manager.DestroyGame( socket_client.Game );
                }
                
                this.logger.LogInformation( $"Connection destroyed -> {socket.ConnectionInfo.ClientIpAddress} ({socket_client.Uuid})" );
                this.client_manager.DeregisterSocketClient( socket );
            };
            socket.OnMessage = ( message ) => {
                try {
                    MessageObject Payload = JsonSerializer.Deserialize<MessageObject>( message ) ?? throw new Exception( "Failed to deserialise payload" );

                    if( Payload.Event is null ) {
                        throw new Exception( "No event handler was passed." );
                    }

                    IncomingEvent Handler = this.handler_manager.GetIncomingEventHandler( Payload.Event ) ?? throw new Exception( "No handler was found for specified identifier" );

                    WebSocketClient SocketClient = this.client_manager.GetWebSocketClient( socket ) ?? throw new Exception( "No SocketClient instance was found for the socket connection" );

                    this.logger.LogInformation( $"Message received from {SocketClient.Uuid} -> {message}" );

                    Handler.Execute( SocketClient, Payload );
                } catch( Exception ex ) {
                    this.logger.LogError( ex, "An error occurred processing a message" );
                }
            };
        } );
        return Task.CompletedTask;
    }

    public Task StopAsync( CancellationToken cancellationToken ) {
        this.client_manager.Dispose();
        this.server.Dispose();
        return Task.CompletedTask;
    }
}
