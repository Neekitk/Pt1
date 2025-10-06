using System;
using Cards;
using Games;
using Players;

namespace CreatureCards
{
    public class CreatureCard : Card
    {
        public int Attack { get; private set; }
        public int Health { get; private set; }
        public CreatureCard(string name, int cost, int attack, int health)
            : base(name, cost)
        {
            Attack = attack;
            Health = health;
        }
        public void IncreaseAttack(int bonus)
        {
            Attack += bonus;
        }
        public override void Play(Player player, Game game)
        {
            Console.WriteLine($"{player.Name} вызывает существо {Name} ({Attack}/{Health}) на поле");
            player.Battlefield.Add(this);
        }
    }
}