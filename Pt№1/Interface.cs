using System;
using Players;
using Games;

namespace Interfaces
{
    public interface IPlayable
    {
        void Play(Player player, Game game);
    }
}