using System;
using System.Text.Json;
using TicTacToeServer.WebSocket.Utilities;

namespace TicTacCore.WebSocket.Handlers.Incoming; 
public class ModifyNicknameHandler : IncomingEvent {
    public string Identifier => "MODIFY_NICKNAME";

    public void Execute( WebSocketClient socket_client, MessageObject data ) {
        socket_client.Nickname = ( ( JsonElement )data.Body[ "nickname" ] ).GetString() ?? "NONAME";
    }
}
