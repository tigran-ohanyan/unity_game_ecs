using System.Collections.Generic;
using Entitas;
using NotImplementedException = System.NotImplementedException;

namespace Code.Gameplay.Features.Effects.System
{
    public class CleanUpProcessedEffects : ICleanupSystem
    {
        private readonly IGroup<GameEntity> _effects;
        private List<GameEntity> _buffer = new(32);

        public CleanUpProcessedEffects(GameContext context)
        {
            _effects = context.GetGroup(GameMatcher.AllOf(GameMatcher.Effect, GameMatcher.Processed));
        }
        public void Cleanup()
        {
            foreach (var effect in _effects.GetEntities(_buffer))
            {
                effect.Destroy();
            }
        }
    }
}