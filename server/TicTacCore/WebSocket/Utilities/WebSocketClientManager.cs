using Fleck;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using TicTacToeServer.WebSocket.Handlers.Outgoing;
using TicTacToeServer.WebSocket.Utilities;

namespace TicTacToeServer.WebSocket.Utilities; 
public class WebSocketClientManager {
    private readonly ILogger<WebSocketClientManager> logger;
    private readonly List<WebSocketClient> clients = [];

    public WebSocketClientManager( ILogger<WebSocketClientManager> logger ) {
        this.logger = logger;
    }

    public WebSocketClient? GetWebSocketClient( string Uuid ) {
        return this.clients.FirstOrDefault( x => x.Uuid == Uuid );
    }

    public WebSocketClient? GetWebSocketClient( IWebSocketConnection socket ) {
        return this.clients.FirstOrDefault( x => x.WebSocketConnection == socket );
    }

    public void RegisterSocketClient( WebSocketClient client ) {
        this.clients.Add( client );
    }

    public void DeregisterSocketClient( WebSocketClient client ) {
        this.clients.Remove( client );
    }

    public void DeregisterSocketClient( IWebSocketConnection socket ) {
        WebSocketClient socket_client = this.GetWebSocketClient( socket ) ?? throw new Exception( "Unable to find socket to deregister" );
        this.clients.Remove( socket_client );
    }

    public void Dispose() {
        foreach( WebSocketClient client in this.clients ) {
            client.Send( new ErrorHandler( "Server is shutting down" ) );
            client.WebSocketConnection.Close();
        }
    }
}
