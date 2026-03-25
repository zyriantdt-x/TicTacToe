using System;
using TicTacToeServer.WebSocket.Utilities;

namespace TicTacToeServer.WebSocket.Handlers.Outgoing; 
public class ErrorHandler : OutgoingEvent {
    public ErrorHandler( string error )
        : base( "ERROR" ) {
        base.AppendObject( "message", error );
        base.AppendObject( "time", DateTime.Now.ToString( "HH::mm:ss" ) );
    }
}
