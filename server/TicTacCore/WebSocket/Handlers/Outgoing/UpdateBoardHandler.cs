using TicTacToeServer.Game;
using TicTacToeServer.WebSocket.Utilities;

namespace TicTacToeServer.WebSocket.Handlers.Outgoing; 
public class UpdateBoardHandler : OutgoingEvent {
    public UpdateBoardHandler( Game.Game gameObject )
        : base( "UPDATE_BOARD" ) {
        base.AppendObject( "board_data", gameObject.GetBoardData() );
    }

    public UpdateBoardHandler( int x, int y, BoardType newType )
        : base( "UPDATE_BOARD" ) {
        base.AppendObject( "x", x );
        base.AppendObject( "y", y );
        base.AppendObject( "new_type", newType );
    }
}
