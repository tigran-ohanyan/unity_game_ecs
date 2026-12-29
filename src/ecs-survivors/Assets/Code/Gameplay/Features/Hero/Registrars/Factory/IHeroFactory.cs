using UnityEngine;

namespace Code.Gameplay.Features.Hero.Registrars.Factory
{
    public interface IHeroFactory
    {
        GameEntity CreateHero(Vector3 startPosition);
    }
}