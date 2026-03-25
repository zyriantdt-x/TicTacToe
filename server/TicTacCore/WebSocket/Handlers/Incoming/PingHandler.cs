using TicTacToeServer.WebSocket.Handlers.Outgoing;
using TicTacToeServer.WebSocket.Utilities;

namespace TicTacToeServer.WebSocket.Handlers.Incoming; 
public class PingHandler : IncomingEvent {
    public string Identifier => "PING";

    public void Execute( WebSocketClient socket_client, MessageObject data ) {
        socket_client.Send( new PongHandler() );
    }
}
