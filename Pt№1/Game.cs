using System;
using Players;

namespace Games
{
    public class Game
    {
        public static Game Instance { get; private set; } = null!;
        public Player Player1 { get; }
        public Player Player2 { get; }
        public Game(Player p1, Player p2)
        {
            Player1 = p1;
            Player2 = p2;
            Instance = this;
        }
        public Player OpponentOf(Player player) => player == Player1 ? Player2 : Player1;
        public void Start()
        {
            Console.WriteLine("=== Начало игры! ===");
            for (int i = 0; i < 3; i++)
            {
                Player1.DrawCard();
                Player2.DrawCard();
            }
            Console.WriteLine("=== Конец демонстрации ===");
        }
    }
}