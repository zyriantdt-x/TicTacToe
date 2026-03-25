using TicTacToeServer.WebSocket.Utilities;

namespace TicTacToeServer.WebSocket.Handlers.Outgoing; 
public class HeyHandler : OutgoingEvent {
    public HeyHandler( string uuid )
        : base( "HEY" ) {
        base.AppendObject( "uuid", uuid );
    }
}
