using System.Collections.Generic;
using Code.Common.Entity;
using Code.Gameplay.Features.CharecterStats;
using Entitas;

namespace Code.Gameplay.Features.Statuses.Systems
{
    public class ApplyFreezeStatusSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _entity;
        private List<GameEntity> _buffer = new List<GameEntity>(32);

        public ApplyFreezeStatusSystem(GameContext gameContext)
        {
            _entity = gameContext.GetGroup(
                GameMatcher.AllOf(
                    GameMatcher.Id,
                    GameMatcher.Status,
                    GameMatcher.Freeze,
                    GameMatcher.ProducerId,
                    GameMatcher.EffectValue,
                    GameMatcher.TargetId
                    )
                    .NoneOf(GameMatcher.Affected)
            );
        }
        public void Execute()
        {
            foreach (var status in _entity.GetEntities(_buffer))
            {
                CreateEntity.Empty()
                    .AddStatsChange(Stats.Speed)
                    .AddTargetId(status.TargetId)
                    .AddProducerId(status.ProducerId)
                    .AddEffectValue(status.EffectValue)
                    .AddApplierStatusLink(status.Id)
                    ;
                
                status.isAffected = true;
            }
        }
    }
}