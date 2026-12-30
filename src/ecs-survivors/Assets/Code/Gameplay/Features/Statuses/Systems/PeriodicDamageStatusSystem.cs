using Code.Gameplay.Common.Time;
using Code.Gameplay.Features.Effects;
using Code.Gameplay.Features.Effects.Factory;
using Entitas;

namespace Code.Gameplay.Features.Statuses.Systems
{
    public class PeriodicDamageStatusSystem : IExecuteSystem
    {
        private readonly ITimeService _timeService;
        private readonly IEffectFactory _effectFactory;
        private readonly IGroup<GameEntity> _entity;

        public PeriodicDamageStatusSystem(GameContext gameContext, ITimeService timeService, IEffectFactory effectFactory)
        {
            _timeService = timeService;
            _effectFactory = effectFactory;
            _entity = gameContext.GetGroup(
                GameMatcher.AllOf(
                    GameMatcher.Status,
                    GameMatcher.EffectValue,
                    GameMatcher.TimerSinceLastTick,
                    GameMatcher.Period,
                    GameMatcher.ProducerId,
                    GameMatcher.TargetId
                    )
            );
        }
        public void Execute()
        {
            foreach (var status in _entity)
            {
                if (status.TimerSinceLastTick >= 0)
                {
                    status.ReplaceTimerSinceLastTick(status.TimerSinceLastTick - _timeService.DeltaTime);
                }
                else
                {
                    status.ReplaceTimerSinceLastTick(status.Period);
                    _effectFactory.CreateEffect(
                        new EffectSetup() 
                        {
                            EffectTypeId = EffectTypeId.Damage,
                            Value = status.EffectValue,
                        },
                        status.ProducerId,
                        status.TargetId
                        );
                }
            }
        }
    }
}