using System.Linq;
using TicTacToeServer.Core;
using TicTacToeServer.Game.Utilities;
using TicTacToeServer.WebSocket.Utilities;

namespace TicTacToeServer.Game; 
public class Game {
    public string Uuid { get; } = GameManager.RandomString( 7 );
    private BoardType[,] board;

    public bool IsMasterPlaying { get; private set; } = true;

    public WebSocketClient MasterPlayer { get; } // naughts
    public WebSocketClient? SlavePlayer { get; private set; } // crosses

    public bool HasStarted { get; private set; } = false;

    public Game( WebSocketClient masterPlayer ) {
        this.board = new BoardType[ 3, 3 ]
        {
            { BoardType.UNFILLED, BoardType.UNFILLED, BoardType.UNFILLED },
            { BoardType.UNFILLED, BoardType.UNFILLED, BoardType.UNFILLED },
            { BoardType.UNFILLED, BoardType.UNFILLED, BoardType.UNFILLED }
        };

        this.MasterPlayer = masterPlayer;
    }

    public bool AddSlavePlayer( WebSocketClient slave_player ) {
        if( this.SlavePlayer is not null ) {
            return false;
        }

        this.SlavePlayer = slave_player;
        this.HasStarted = true;

        return true;
    }

    public bool ModifyBox( Vector2 position, BoardType type, bool force = false ) {
        if( this.board[ position.X, position.Y ] != BoardType.UNFILLED && !force ) {
            return false;
        }

        this.board[ position.X, position.Y ] = type;
        return true;
    }

    public void SendToPlayers( OutgoingEvent handler ) {
        this.MasterPlayer.Send( handler );
        this.SlavePlayer?.Send( handler );
    }

    public void NextPlayer() {
        this.IsMasterPlaying = !this.IsMasterPlaying;
    }

    public bool CheckForWin() {
        ArrayHandling<BoardType> array_handler = new();

        for( int i = 0; i <= 2; i++ ) {
            BoardType[] array = array_handler.GetRow( this.board, i );
            BoardType item = array.FirstOrDefault();
            bool match = array.Skip( 1 ).All( x => x == item && x != BoardType.UNFILLED );
            if( match ) {
                return true;
            }
        }

        for( int i = 0; i <= 2; i++ ) {
            BoardType[] array = array_handler.GetColumn( this.board, i );
            BoardType item = array.FirstOrDefault();
            bool match = array.Skip( 1 ).All( x => x == item && x != BoardType.UNFILLED );
            if( match ) {
                return true;
            }
        }

        return ( this.board[ 0, 0 ] != BoardType.UNFILLED && this.board[ 0, 0 ] == this.board[ 1, 1 ]
              && this.board[ 1, 1 ] == this.board[ 2, 2 ] )
              || ( this.board[ 0, 2 ] != BoardType.UNFILLED && this.board[ 0, 2 ] == this.board[ 1, 1 ]
              && this.board[ 1, 1 ] == this.board[ 2, 0 ] );
    }

    public void Dispose() {
        this.MasterPlayer.EndGame();
        this.SlavePlayer?.EndGame();
    }

    public BoardType[,] GetBoardData() {
        return this.board;
    }
}

public enum BoardType {
    UNFILLED,
    NAUGHT,
    CROSS
}
