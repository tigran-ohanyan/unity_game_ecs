using System.Collections.Generic;
using Entitas;

namespace Code.Gameplay.Features.Hero.Systems
{
    public class FinalizeHeroDeathProcessing : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _hero;
        private List<GameEntity> _buffer = new  List<GameEntity>(128);

        public FinalizeHeroDeathProcessing(GameContext gameContext)
        {
            _hero = gameContext.GetGroup(
                GameMatcher.AllOf(
                    GameMatcher.Hero,
                    GameMatcher.Dead,
                    GameMatcher.ProcessingDeath
                )
            );
        }
        public void Execute()
        {
            foreach (GameEntity hero in _hero.GetEntities(_buffer))
            {
                hero.isProcessingDeath = false;
            }
        }
    }
}