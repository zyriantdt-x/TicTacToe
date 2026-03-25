using TicTacToeServer.WebSocket.Utilities;

namespace TicTacToeServer.WebSocket.Handlers.Outgoing; 
public class PlayerJoinedHandler : OutgoingEvent {
    public PlayerJoinedHandler( string uuid )
        : base( "PLAYER_JOINED" ) {
        base.AppendObject( "uuid", uuid );
    }
}
