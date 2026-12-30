using System.Collections.Generic;
using Entitas;

namespace Code.Gameplay.Features.Statuses.Systems
{
    public class CleanupUnappliedStatuses : ICleanupSystem
    {
        private readonly IGroup<GameEntity> _statuses;
        private List<GameEntity> _buffer = new List<GameEntity>(32);

        public CleanupUnappliedStatuses(GameContext gameContext)
        {
            _statuses = gameContext.GetGroup(
                GameMatcher.AllOf(
                    GameMatcher.Unapplied,
                    GameMatcher.Status
                    )
                );
        }
        public void Cleanup()
        {
            foreach (var status in _statuses.GetEntities(_buffer))
            {
                status.isDestructed = true;
            }
        }
    }
}