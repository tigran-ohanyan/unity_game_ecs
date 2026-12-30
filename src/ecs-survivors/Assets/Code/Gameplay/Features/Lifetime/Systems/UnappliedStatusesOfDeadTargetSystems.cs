using System.Collections.Generic;
using Entitas;

namespace Code.Gameplay.Features.Lifetime.Systems
{
    public class UnappliedStatusesOfDeadTargetSystems : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _statuses;
        private readonly IGroup<GameEntity> _dead;

        public UnappliedStatusesOfDeadTargetSystems(GameContext gameContext)
        {
            _statuses = gameContext.GetGroup(
                GameMatcher.AllOf(
                    GameMatcher.Status,
                    GameMatcher.TargetId)
                )
                ;
            
            _dead = gameContext.GetGroup(
                    GameMatcher.AllOf(
                        GameMatcher.Id,
                        GameMatcher.Dead)
                )
                ;
        }
        public void Execute()
        {
            foreach (var dead in _dead)
            {
                foreach (GameEntity status in _statuses)
                {
                    if (status.TargetId == dead.Id)
                    {
                        status.isUnapplied = true;
                    }
                }
            }
        }
    }
}