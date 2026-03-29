using Fleck;
using System.Text.Json;

namespace TicTacToeServer.WebSocket.Utilities;

public class WebSocketClient {
    public string Uuid { get; set; }
    public IWebSocketConnection WebSocketConnection { get; set; }
    public Game.Game? Game { get; private set; }

    public bool IsMaster => this.Game?.MasterPlayer == this;

    public string Nickname { get; set; }
    public WebSocketClient( string uuid, IWebSocketConnection socket ) {
        this.Uuid = uuid;
        this.WebSocketConnection = socket;
        this.Nickname = "Player";
    }

    public void Send( OutgoingEvent Event ) {
        this.WebSocketConnection.Send( JsonSerializer.Serialize( Event.Body ) );
    }

    public bool SetGame( Game.Game game ) {
        if( this.Game is not null ) {
            return false;
        }

        this.Game = game;
        return true;
    }

    public void EndGame() {
        this.Game = null;
    }
}
