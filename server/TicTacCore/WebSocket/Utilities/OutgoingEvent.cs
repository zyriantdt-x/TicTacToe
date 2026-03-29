using System.Text.Json;

namespace TicTacToeServer.WebSocket.Utilities; 
public partial class OutgoingEvent {
    public MessageObject Body;

    public OutgoingEvent( string EventName ) {
        this.Body = new MessageObject( EventName );
    }

    protected void AppendObject( string key, JsonElement val ) {
        this.Body.Body.Add( key, val );
    }

    public override string ToString() {
        return JsonSerializer.Serialize( this.Body );
    }
}
