using System.Text.Json;
using TicTacToeServer.Game;
using TicTacToeServer.Game.Utilities;
using TicTacToeServer.WebSocket.Handlers.Outgoing;
using TicTacToeServer.WebSocket.Utilities;

namespace TicTacToeServer.WebSocket.Handlers.Incoming;

public class ModifyBoxHandler : IncomingEvent {
    public string Identifier => "MODIFY_BOX";

    private readonly GameManager game_manager;

    public ModifyBoxHandler( GameManager game_manager ) {
        this.game_manager = game_manager;
    }

    public void Execute( WebSocketClient socket_client, MessageObject data ) // X, Y
    {
        Vector2 location = new( ( ( JsonElement )data.Body[ "x" ] ).GetInt32(), ( ( JsonElement )data.Body[ "y" ] ).GetInt32() );

        BoardType boardType = socket_client.Game?.MasterPlayer.Uuid == socket_client.Uuid
            ? BoardType.NAUGHT
            : BoardType.CROSS;

        if( socket_client.Game is null ) {
            socket_client.Send( new ErrorHandler( "Game is null" ) );
            return;
        }

        if( !socket_client.Game.HasStarted ) {
            socket_client.Send( new ErrorHandler( "Game has not started" ) );
            return;
        }

        if( ( socket_client.IsMaster && socket_client.Game.IsMasterPlaying ) ||
            ( !socket_client.IsMaster && !socket_client.Game.IsMasterPlaying ) ) {

            if( !socket_client.Game.ModifyBox( location, boardType ) ) {
                socket_client.Send( new ErrorHandler( "Box is already filled" ) );
                return;
            }


            socket_client.Game.SendToPlayers( new UpdateBoardHandler( location.X, location.Y, boardType ) );

            if( socket_client.Game.CheckForWin() ) {
                socket_client.Game.SendToPlayers( new PlayerWonHandler( socket_client.Uuid, socket_client.Nickname ) );
                this.game_manager.DestroyGame( socket_client.Game );
                return;
            }

            socket_client.Game.NextPlayer();
        } else {
            socket_client.Send( new ErrorHandler( "Not your go" ) );
        }
    }
}
