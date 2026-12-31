using System.Collections.Generic;
using Entitas;

namespace Code.Gameplay.Features.Enchants.Systems
{
    public class ApplyPoisonEnchantVisualSystem : ReactiveSystem<GameEntity>
    {
        public ApplyPoisonEnchantVisualSystem(GameContext gameContext) : base(gameContext)
        {
            
        }

        protected override ICollector<GameEntity> GetTrigger(IContext<GameEntity> context)
        {
            return context.CreateCollector(
                GameMatcher.AllOf(
                    GameMatcher.EnchantVisuals,
                    GameMatcher.Armament,
                    GameMatcher.PoisonEnchant
                    ).Added()
                );
        }

        protected override bool Filter(GameEntity entity)
        {
            return entity.hasEnchantVisuals && entity.isArmament;
        }

        protected override void Execute(List<GameEntity> entities)
        {
            foreach (var entity in entities)
            {
                entity.EnchantVisuals.ApplyPoison();
            }
        }
    }
}