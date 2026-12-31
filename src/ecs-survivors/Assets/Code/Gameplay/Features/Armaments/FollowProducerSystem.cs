using Entitas;

namespace Code.Gameplay.Features.Armaments
{
    public class FollowProducerSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _follower;
        private readonly IGroup<GameEntity> _producers;

        public FollowProducerSystem(GameContext gameContext)
        {
            _follower = gameContext.GetGroup(
                GameMatcher.AllOf(
                    GameMatcher.FollowingProducer,
                    GameMatcher.WorldPosition,
                    GameMatcher.ProducerId)
                );
            
            _producers = gameContext.GetGroup(
                GameMatcher.AllOf(
                    GameMatcher.Id,
                    GameMatcher.WorldPosition
                    )
            );
        }
        public void Execute()
        {
            foreach (var follower in _follower)
            {
                foreach (var producer in _producers)
                {
                    if (follower.ProducerId == producer.Id)
                    {
                        follower.ReplaceWorldPosition(producer.WorldPosition);
                    }
                }
            }
        }
    }
}