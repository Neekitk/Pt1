using System;
using Cards;
using Exceptions;
using Games;
using Players;

namespace ItemCards
{
    public class ItemCard : Card
    {
        public int Bonus { get; }
        public ItemCard(string name, int cost, int bonus)
            : base(name, cost)
        {
            Bonus = bonus;
        }
        public override void Play(Player player, Game game)
        {
            if (player.Battlefield.Count == 0)
                throw new InvalidCardActionException($"{player.Name} не имеет существ для использования предмета");
            var target = player.Battlefield[0];
            target.IncreaseAttack(Bonus);
            Console.WriteLine($"{player.Name} использует {Name} на {target.Name}, усиливая атаку на {Bonus}");
        }
    }
}