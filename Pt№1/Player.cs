using System;
using Exceptions;
using Cards;
using Games;
using CreatureCards;

namespace Players
{
    public class Player
    {
        public string Name { get; }
        public int Health { get; private set; } = 20;
        public Queue<Card> Deck { get; }
        public List<CreatureCard> Battlefield { get; } = new();
        public Stack<Card> DiscardPile { get; } = new();
        public Player(string name, Queue<Card> deck)
        {
            Name = name;
            Deck = deck;
        }
        public void DrawCard()
        {
            if (Deck.Count == 0)
                throw new InvalidOperationException($"{Name} не может взять карту — колода пуста");

            var card = Deck.Dequeue();
            Console.WriteLine($"{Name} берёт карту: {card}");
            PlayCard(card);
        }
        public void PlayCard(Card card)
        {
            try
            {
                card.Play(this, Game.Instance);
                DiscardPile.Push(card);
            }
            catch (InvalidCardActionException ex)
            {
                Console.WriteLine($"Ошибка игрового действия: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Неожиданная ошибка при розыгрыше карты {card.Name}: {ex.Message}");
            }
        }
        public void TakeDamage(int amount)
        {
            Health -= amount;
            Console.WriteLine($"{Name} получает {amount} урона. Осталось здоровья: {Health}");
        }
    }
}