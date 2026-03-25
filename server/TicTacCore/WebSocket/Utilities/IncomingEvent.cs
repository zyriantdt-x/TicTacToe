namespace TicTacToeServer.WebSocket.Utilities; 
public interface IncomingEvent {
    string Identifier { get; }
    void Execute( WebSocketClient socket_client, MessageObject data );
}
public enum IncomingEventType {
    HANDSHAKE,
    NOT_HANDSHAKE
}
