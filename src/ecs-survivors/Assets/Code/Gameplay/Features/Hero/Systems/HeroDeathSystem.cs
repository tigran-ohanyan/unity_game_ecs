using System;
using Entitas;

namespace Code.Gameplay.Features.Hero.Systems
{
    public class HeroDeathSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _entity;

        public HeroDeathSystem(GameContext gameContext)
        {
            _entity = gameContext.GetGroup(
                GameMatcher.AllOf(
                    GameMatcher.Hero,
                    GameMatcher.Dead,
                    GameMatcher.ProcessingDeath
                ));
        }
        public void Execute()
        {
            foreach (var hero in _entity)
            {
                hero.isMovementAvialable = false;
                if (hero.hasHeroAnimator)
                    hero.HeroAnimator.PlayDied();
            }
        }
    }
}