using System.Collections.Generic;

namespace TicTacToeServer.WebSocket.Utilities; 
public class MessageObject {
    public string Event { get; }
    public Dictionary<string, object> Body { get; set; } = [];

    public MessageObject( string Event ) {
        this.Event = Event;
    }
}
