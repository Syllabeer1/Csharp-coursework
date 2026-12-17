
using System.Collections.Generic;
using Dice100.src;


Player player = new Player();

List<Player> players = new List<Player>();
players.Add(player);
Game game = new Game (players);
game.Run();
