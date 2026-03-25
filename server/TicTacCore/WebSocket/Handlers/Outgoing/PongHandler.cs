using System;
using TicTacToeServer.WebSocket.Utilities;

namespace TicTacToeServer.WebSocket.Handlers.Outgoing; 
public class PongHandler : OutgoingEvent {
    public PongHandler()
        : base( "PONG" ) {
        base.AppendObject( "date", DateTime.Now.ToString() );
    }
}
