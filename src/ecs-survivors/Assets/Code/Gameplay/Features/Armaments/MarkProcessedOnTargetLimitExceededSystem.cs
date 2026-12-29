using System;
using Entitas;

namespace Code.Gameplay.Features.Armaments
{
    public class MarkProcessedOnTargetLimitExceededSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _entity;

        public MarkProcessedOnTargetLimitExceededSystem(GameContext gameContext)
        {
            _entity = gameContext.GetGroup(
                GameMatcher.AllOf(
                    GameMatcher.Armament,
                    GameMatcher.TargetLimit,
                    GameMatcher.ProcessedTargets)
                );
        }
        public void Execute()
        {
            foreach (var armament in _entity)
            {
                if (armament.ProcessedTargets.Count >= armament.TargetLimit)
                {
                    armament.isProcessed = false;
                }
            }
        }
    }
}