using System;
using Cards;
using Games;
using Players;

namespace SpellCards
{
    public class SpellCard : Card
    {
        public int Damage { get; }

        public SpellCard(string name, int cost, int damage)
            : base(name, cost)
        {
            Damage = damage;
        }

        public override void Play(Player player, Game game)
        {
            Console.WriteLine($"{player.Name} разыгрывает заклинание {Name}, нанося {Damage} урона противнику!");
            game.OpponentOf(player).TakeDamage(Damage);
        }
    }
}
