using Entitas;

namespace Code.Gameplay.Features.Effects.System
{
    public class RemoveEffectsWithoutTargetsSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _effects;

        public RemoveEffectsWithoutTargetsSystem(GameContext gameContext)
        {
            _effects = gameContext.GetGroup(GameMatcher.AllOf(
                GameMatcher.EffectValue,
                GameMatcher.TargetId
                )
            );
        }
        public void Execute()
        {
            foreach (var effect in _effects)
            {
                var target = effect.Target();
                if (target == null)
                {
                    effect.Destroy();
                }
            }
        }
    }
}