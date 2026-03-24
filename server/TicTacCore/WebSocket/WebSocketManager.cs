using Fleck;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Threading;
using System.Threading.Tasks;
using TicTacCore.Options;
using TicTacToeServer.WebSocket.Handlers;
using TicTacToeServer.WebSocket.Handlers.Outgoing;
using TicTacToeServer.WebSocket.Utilities;

namespace TicTacToeServer.WebSocket; 
internal class WebSocketManager : IHostedService {
    private readonly ILogger<WebSocketManager> logger;
    private readonly IWebSocketServer server;
    private readonly WebSocketClientManager client_manager;
    private readonly WebSocketHandlerManager handler_manager;

    public WebSocketManager( ILogger<WebSocketManager> logger,
                             WebSocketClientManager client_manager, 
                             WebSocketHandlerManager handler_manager, 
                             IOptions<ServerOptions> options ) {
        this.logger = logger;
        this.client_manager = client_manager;
        this.handler_manager = handler_manager;
        this.server = new WebSocketServer( $"ws://{options.Value.Host}:{options.Value.Port}" );
        FleckLog.Level = Fleck.LogLevel.Info;
    }

    public Task StartAsync( CancellationToken cancellationToken ) {
        this.server.Start( socket => {
            socket.OnOpen = () => {
                var Uuid = Guid.NewGuid().ToString();
                log.Info( "Connection created -> " + socket.ConnectionInfo.ClientIpAddress + " (" + Uuid + ")" );
                var socketClient = new WebSocketClient( Uuid, socket );
                _webSocketClientManager.RegisterSocketClient( socketClient );
                socketClient.Send( new HeyHandler( Uuid ) );
            };

            socket.OnClose = () => {
                var socketClient = _webSocketClientManager.GetWebSocketClient( socket );
                GameEnvironment.GetGameManager().DestroyGame( socketClient.Game );
                log.Info( "Connection destroyed -> " + socket.ConnectionInfo.ClientIpAddress + " (" + socketClient.Uuid + ")" );
                _webSocketClientManager.DeregisterSocketClient( socket );
            };
            socket.OnMessage = ( message ) => {
                try {
                    var Payload = JsonConvert.DeserializeObject<MessageObject>( message );
                    if( Payload.Event == null )
                        throw new Exception( "No event handler was passed." );

                    var Handler = _webSocketHandlerManager.GetIncomingEventHandler( Payload.Event );
                    if( Handler == null )
                        throw new Exception( "No handler was found for specified identifier" );

                    var SocketClient = _webSocketClientManager.GetWebSocketClient( socket );
                    if( SocketClient == null )
                        throw new Exception( "No SocketClient instance was found for the socket connection" );

                    LogMessage( SocketClient.Uuid, message );

                    Handler.Execute( SocketClient, Payload );
                } catch( Exception ex ) {
                    log.Error( ex );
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
