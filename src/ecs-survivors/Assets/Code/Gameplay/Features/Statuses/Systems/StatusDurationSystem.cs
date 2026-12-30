using Code.Gameplay.Common.Time;
using Entitas;

namespace Code.Gameplay.Features.Statuses.Systems
{
    public class StatusDurationSystem : IExecuteSystem
    {
        private readonly ITimeService _timeService;
        private readonly IGroup<GameEntity> _entity;

        public StatusDurationSystem(GameContext gameContext, ITimeService timeService)
        {
            _timeService = timeService;
            _entity = gameContext.GetGroup(
                GameMatcher.AllOf(
                    GameMatcher.Status,
                    GameMatcher.Duration,
                    GameMatcher.TimeLeft
                    )
            );
        }
        public void Execute()
        {
            foreach (var status in _entity.GetEntities())
            {
                if (status.TimeLeft >= 0)
                {
                    status.ReplaceTimeLeft(status.TimeLeft - _timeService.DeltaTime); 
                }
                else
                {
                    status.isUnapplied = true;
                }
            }
        }
    }
}