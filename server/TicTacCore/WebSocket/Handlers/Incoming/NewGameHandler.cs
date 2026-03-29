using TicTacToeServer.Game;
using TicTacToeServer.WebSocket.Handlers.Outgoing;
using TicTacToeServer.WebSocket.Utilities;

namespace TicTacToeServer.WebSocket.Handlers.Incoming; 
public class NewGameHandler : IncomingEvent {
    public string Identifier => "NEW_GAME";

    private readonly GameManager game_manager;

    public NewGameHandler( GameManager game_manager ) {
        this.game_manager = game_manager;
    }

    public void Execute( WebSocketClient socket_client, MessageObject data ) {
        Game.Game game = this.game_manager.CreateGame( socket_client );
        if( !socket_client.SetGame( game ) ) {
            socket_client.Send( new ErrorHandler( "Already in game" ) );
            this.game_manager.DestroyGame( game );
            return;
        }

        socket_client.Send( new EstablishNewGameHandler( game ) );
        socket_client.Send( new UpdateBoardHandler( game ) );
    }
}
