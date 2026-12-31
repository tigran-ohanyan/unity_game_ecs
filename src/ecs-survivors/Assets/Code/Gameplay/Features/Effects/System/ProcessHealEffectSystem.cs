using Entitas;
using UnityEngine;

namespace Code.Gameplay.Features.Effects.System
{
    public class ProcessHealEffectSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _effects;

        public ProcessHealEffectSystem(GameContext gameContext)
        {
            _effects = gameContext.GetGroup(GameMatcher.AllOf(
                GameMatcher.HealEffect,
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

                effect.isProcessed = true;

                if (target == null || target.isDead)
                    continue;

                if (target.hasMaxHP && target.hasCurrentHP)
                {
                    var effectEffectValue = Mathf.Min(target.CurrentHP + effect.EffectValue, target.MaxHP);
                    target.ReplaceCurrentHP(effectEffectValue);
                }
            }
        }
    }
}