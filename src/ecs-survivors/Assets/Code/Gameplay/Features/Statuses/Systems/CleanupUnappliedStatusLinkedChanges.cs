using System.Collections.Generic;
using Entitas;

namespace Code.Gameplay.Features.Statuses.Systems
{
    public class CleanupUnappliedStatusLinkedChanges : ICleanupSystem
    {
        private readonly GameContext _gameContext;
        private readonly IGroup<GameEntity> _statuses;
        private List<GameEntity> _buffer = new List<GameEntity>(32);

        public CleanupUnappliedStatusLinkedChanges(GameContext gameContext)
        {
            _gameContext = gameContext;
            _statuses = gameContext.GetGroup(
                GameMatcher.AllOf(
                    GameMatcher.Id,
                    GameMatcher.Unapplied,
                    GameMatcher.Status
                    )
                );
        }
        public void Cleanup()
        {
            foreach (var status in _statuses.GetEntities(_buffer))
            {
                foreach (var entity in _gameContext.GetEntitiesWithApplierStatusLink(status.Id))
                {
                    entity.isDestructed = true;
                }
            }
        }
    }
}