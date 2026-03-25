using TicTacToeServer.WebSocket.Utilities;

namespace TicTacToeServer.WebSocket.Handlers.Outgoing; 
public class EstablishNewGameHandler : OutgoingEvent {
    public EstablishNewGameHandler( Game.Game game )
        : base( "ESTABLISH_NEW_GAME" ) {
        base.AppendObject( "uuid", game.Uuid );
    }
}
