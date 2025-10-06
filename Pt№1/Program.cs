using System;
using System.Collections.Generic;
using Cards;
using CreatureCards;
using Games;
using ItemCards;
using Players;
using SpellCards;

public class Program
{
    public static void Main()
    {
        var deck1 = new Queue<Card>(new List<Card>
        {
            new CreatureCard("Орк", 2, 3, 2),
            new SpellCard("Огненный шар", 3, 4),
            new ItemCard("Меч героя", 1, 2)
        });
        var deck2 = new Queue<Card>(new List<Card>
        {
            new CreatureCard("Эльф", 2, 2, 3),
            new SpellCard("Молния", 3, 5),
            new ItemCard("Щит защитника", 1, 1)
        });
        var p1 = new Player("Игрок 1", deck1);
        var p2 = new Player("Игрок 2", deck2);
        var game = new Game(p1, p2);
        game.Start();
    }
}