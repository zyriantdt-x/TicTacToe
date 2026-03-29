using System;
using System.Text.Json;
using TicTacToeServer.Game;
using TicTacToeServer.WebSocket.Handlers.Outgoing;
using TicTacToeServer.WebSocket.Utilities;

namespace TicTacToeServer.WebSocket.Handlers.Incoming;

public class JoinGameHandler : IncomingEvent {
    public string Identifier => "JOIN_GAME";

    private readonly GameManager game_manager;

    public JoinGameHandler( GameManager game_manager ) {
        this.game_manager = game_manager;
    }

    public void Execute( WebSocketClient socket_client, MessageObject data ) // GameId
    {
        string? game_id = ( ( JsonElement )data.Body[ "uuid" ] ).GetString();
        if( game_id is null ) {
            socket_client.Send( new ErrorHandler( "Game is null" ) );
            return;
        }

        Game.Game? game = this.game_manager.GetGame( game_id );
        if( game is null ) {
            socket_client.Send( new ErrorHandler( "Game doesn't exist" ) );
            return;
        }

        if( !game.AddSlavePlayer( socket_client ) ) {
            socket_client.Send( new ErrorHandler( "Game already has two players" ) );
            return;
        }

        socket_client.SetGame( game );
        socket_client.Send( new EstablishNewGameHandler( game ) );
        socket_client.Send( new UpdateBoardHandler( game ) );
        game.MasterPlayer.Send( new PlayerJoinedHandler( socket_client.Uuid ) );
    }
}
