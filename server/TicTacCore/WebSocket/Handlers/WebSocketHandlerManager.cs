using System.Collections.Generic;
using System.Linq;
using TicTacCore.WebSocket.Handlers.Incoming;
using TicTacToeServer.WebSocket.Handlers.Incoming;
using TicTacToeServer.WebSocket.Utilities;

namespace TicTacToeServer.WebSocket.Handlers; 
public class WebSocketHandlerManager {
    private readonly List<IncomingEvent> incoming_events = [];

    public WebSocketHandlerManager() {
        this.RegisterIncoming();
    }

    private void RegisterIncoming() {
        this.incoming_events.Add( new PingHandler() );

        this.incoming_events.Add( new ModifyBoxHandler() );

        this.incoming_events.Add( new NewGameHandler() );
        this.incoming_events.Add( new JoinGameHandler() );

        this.incoming_events.Add( new ModifyNicknameHandler() );

        this.incoming_events.Add( new SendMessageHandler() );
    }

    public IncomingEvent? GetIncomingEventHandler( string identifier ) {
        return this.incoming_events.FirstOrDefault( x => x.Identifier == identifier );
    }
}
