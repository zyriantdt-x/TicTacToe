using System;
using TicTacToeServer.Game;
using TicTacToeServer.Game.Utilities;
using TicTacToeServer.WebSocket.Handlers.Outgoing;
using TicTacToeServer.WebSocket.Utilities;

namespace TicTacToeServer.WebSocket.Handlers.Incoming; 
public class ModifyBoxHandler : IncomingEvent {
    public string Identifier => "MODIFY_BOX";

    public void Execute( WebSocketClient socket_client, MessageObject data ) // X, Y
    {
        Vector2 location = new( Convert.ToInt32( data.Body[ "x" ] ), Convert.ToInt32( data.Body[ "y" ] ) );

        BoardType boardType = socket_client.Game?.MasterPlayer.Uuid == socket_client.Uuid
            ? BoardType.NAUGHT
            : BoardType.CROSS;

        if( socket_client.Game is null ) {
            socket_client.Send( new ErrorHandler( "Game is null" ) );
            return;
        }

        if( !socket_client.Game.HasStarted ) {
            socket_client.Send( new ErrorHandler( "Game hasn't started" ) );
            return;
        }

        if( ( socket_client.Game.MasterPlayer.Uuid == socket_client.Uuid && socket_client.Game.IsHostPlaying ) ||
            ( socket_client.Game.SlavePlayer!.Uuid == socket_client.Uuid && !socket_client.Game.IsHostPlaying ) ) {

            if( socket_client.Game.ModifyBox( location, boardType ) ) {
                socket_client.Game.SendToPlayers( new UpdateBoardHandler( location.X, location.Y, boardType ) );

                if( socket_client.Game.CheckForWin() ) {
                    socket_client.Game.SendToPlayers( new PlayerWonHandler( socket_client.Uuid, socket_client.Nickname ) );
                    socket_client.Game.Dispose();
                    return;
                }

                socket_client.Game.NextPlayer();
            } else {
                socket_client.Send( new ErrorHandler( "Box is already filled" ) );
            }
        } else {
            socket_client.Send( new ErrorHandler( "Not your go" ) );
        }
    }
}
