using System.Collections.Generic;
using System.Linq;
using TicTacCore.WebSocket.Handlers.Incoming;
using TicTacToeServer.WebSocket.Handlers.Incoming;
using TicTacToeServer.WebSocket.Utilities;

namespace TicTacToeServer.WebSocket.Handlers; 
public class WebSocketHandlerManager {
    private readonly ICollection<IncomingEvent> incoming_events = [];

    public WebSocketHandlerManager(ICollection<IncomingEvent> incoming_events) {
        this.incoming_events = incoming_events;
    }

    public IncomingEvent? GetIncomingEventHandler( string identifier ) {
        return this.incoming_events.FirstOrDefault( x => x.Identifier == identifier );
    }
}
