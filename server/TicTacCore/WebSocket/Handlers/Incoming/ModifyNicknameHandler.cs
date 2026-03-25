using System;
using TicTacToeServer.WebSocket.Utilities;

namespace TicTacCore.WebSocket.Handlers.Incoming; 
public class ModifyNicknameHandler : IncomingEvent {
    public string Identifier => "MODIFY_NICKNAME";

    public void Execute( WebSocketClient socket_client, MessageObject data ) {
        socket_client.Nickname = Convert.ToString( data.Body[ "nickname" ] ) ?? "NONAME";
    }
}
