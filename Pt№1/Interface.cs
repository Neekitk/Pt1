using System;
using Players;

namespace Interfaces
{
    public interface IPlayable
    {
        void Play(Player player, Game game);
    }
}