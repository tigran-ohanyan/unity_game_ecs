using Code.Gameplay.Features.TargetCollection;
using Entitas;

namespace Code.Gameplay.Features.Armaments
{
    public class FinalizeProcessedArmamentsSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _entity;

        public FinalizeProcessedArmamentsSystem(GameContext gameContext)
        {
            _entity = gameContext.GetGroup(
                GameMatcher.AllOf(
                    GameMatcher.Armament,
                    GameMatcher.Processed)
            );
        }
        public void Execute()
        {
            foreach (var armament in _entity)
            {
                armament.RemoveTargetCollectionComponents();
                armament.isDestructed = true;
            }
        }
    }
}