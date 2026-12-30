using System.Collections.Generic;
using Code.Gameplay.Features.Effects;
using Entitas;

namespace Code.Gameplay.Features.Statuses.Systems.StatusVisuals
{
    public class UnapplyPoisonVisualsSystem : ReactiveSystem<GameEntity>
    {
        public UnapplyPoisonVisualsSystem(GameContext game) : base(game)
        {
        }
        
        protected override ICollector<GameEntity> GetTrigger(IContext<GameEntity> context)
        {
            return context.CreateCollector(
                GameMatcher.AllOf(
                    GameMatcher.Status,
                    GameMatcher.Poison,
                    GameMatcher.Unapplied)
                    .Added()
                );
        }

        protected override bool Filter(GameEntity entity)
        {
            return entity.isPoison && entity.isStatus && entity.hasTargetId;
        }

        protected override void Execute(List<GameEntity> statuses)
        {
            foreach (var status in statuses)
            {
                var target = status.Target();
                if (target is { hasStatusVisuals: true })
                {
                    target.StatusVisuals.UnapplyPoison();
                }
            }
        }
    }
}