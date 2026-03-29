using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using TicTacToeServer.WebSocket.Utilities;

namespace TicTacToeServer.Game; 
public class GameManager {
    private readonly ILogger<GameManager> logger;

    private readonly List<Game> games;

    public GameManager( ILogger<GameManager> logger ) {
        this.games = new List<Game>();
        this.logger = logger;
    }

    public Game CreateGame( WebSocketClient master ) {
        Game game = new( master );
        this.games.Add( game );
        this.logger.LogInformation( $"Created game -> {game.Uuid} - Master: {game.MasterPlayer.Uuid}" );
        return game;
    }

    public void DestroyGame( Game game ) {
        game.Dispose();
        this.games.Remove( game );
        this.logger.LogInformation( $"Destroyed game -> {game.Uuid} - Master: {game.MasterPlayer.Uuid}" );
    }

    public Game? GetGame( string uuid ) {
        return this.games.FirstOrDefault( x => x.Uuid == uuid );
    }
    public static string RandomString( int length ) {
        Random random = new();
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        return new string( Enumerable.Repeat( chars, length )
            .Select( s => s[ random.Next( s.Length ) ] ).ToArray() );
    }
}
