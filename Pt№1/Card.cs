using System;
using Interfaces;
using Players;
using Games;

namespace Cards
{
    public abstract class Card : IPlayable
    {
        public string Name { get; }
        public int Cost { get; }
        protected Card(string name, int cost)
        {
            Name = name;
            Cost = cost;
        }
        public abstract void Play(Player player, Game game);
        public override string ToString() => $"{Name} (Цена: {Cost})";
    }
}