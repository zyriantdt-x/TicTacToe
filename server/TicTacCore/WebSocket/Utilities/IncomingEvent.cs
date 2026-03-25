namespace TicTacToeServer.WebSocket.Utilities; 
public interface IncomingEvent {
    string Identifier { get; }
    void Execute( WebSocketClient SocketClient, MessageObject Data );
}
public enum IncomingEventType {
    HANDSHAKE,
    NOT_HANDSHAKE
}
