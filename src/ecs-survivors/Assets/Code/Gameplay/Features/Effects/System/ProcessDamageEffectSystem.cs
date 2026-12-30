using Entitas;

namespace Code.Gameplay.Features.Effects.System
{
    public class ProcessDamageEffectSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _effects;

        public ProcessDamageEffectSystem(GameContext gameContext)
        {
            _effects = gameContext.GetGroup(GameMatcher.AllOf(
                GameMatcher.DamageEffect,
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
                
                target.ReplaceCurrentHP(target.CurrentHP - effect.EffectValue);
                
                if(target.hasDamageTakenAnimator){
                    target.DamageTakenAnimator.PlayDamageTaken();
                }
            }
        }
    }
}