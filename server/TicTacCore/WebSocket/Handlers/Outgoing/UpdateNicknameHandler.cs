using TicTacToeServer.WebSocket.Utilities;

namespace TicTacCore.WebSocket.Handlers.Outgoing; 
public class UpdateNicknameHandler : OutgoingEvent {
    public UpdateNicknameHandler()
        : base( "UPDATE_NICKNAME" ) {

    }
}
