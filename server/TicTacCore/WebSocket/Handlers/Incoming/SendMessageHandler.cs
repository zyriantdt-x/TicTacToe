using System;
using System.Text.Json;
using TicTacCore.WebSocket.Handlers.Outgoing;
using TicTacToeServer.WebSocket.Handlers.Outgoing;
using TicTacToeServer.WebSocket.Utilities;

namespace TicTacCore.WebSocket.Handlers.Incoming; 
public class SendMessageHandler : IncomingEvent {
    public string Identifier => "SEND_MESSAGE";

    public void Execute( WebSocketClient socket_client, MessageObject data ) {
        string? message = ( ( JsonElement )data.Body[ "message" ] ).GetString();
        if( String.IsNullOrWhiteSpace( message ) ) {
            socket_client.Send( new ErrorHandler( "Chat message cannot be null, empty or solely whitespace" ) );
            return;
        }

        if( message.Contains( '<' ) || message.Contains( '>' ) ) {
            socket_client.Send( new ErrorHandler( "Chat message can't contain special characters" ) );
            return;
        }

        if( socket_client.Game is null) {
            socket_client.Send( new ErrorHandler( "Game is null" ) );
            return;
        }

        if( !socket_client.Game.HasStarted ) {
            socket_client.Send( new ErrorHandler( "Game hasn't started" ) );
            return;
        }

        socket_client.Game.SendToPlayers( new ReceiveMessageHandler( socket_client.Nickname, message, DateTime.Now.ToString( "HH:mm:ss" ) ) );
    }
}
