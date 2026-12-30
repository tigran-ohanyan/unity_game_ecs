using System.Collections.Generic;
using Code.Gameplay.Features.CharecterStats;
using Code.Gameplay.Features.CharecterStats.Indexing;
using Code.Gameplay.Features.Statuses;
using Code.Gameplay.Features.Statuses.Indexing;
using Entitas;

namespace Code.Gameplay.Common.EntityIndices
{
    public static class GameEntityIndicesExtensions
    {
        public static HashSet<GameEntity> TargetStatusesOfType(this GameContext gameContext, StatusTypeId statusTypeId, int targetId)
        {
            return ((EntityIndex<GameEntity, StatusKey>)gameContext.GetEntityIndex(GameEntityIndices.StatusesOfType))
                .GetEntities(new StatusKey(targetId, statusTypeId));
        }
        
        public static HashSet<GameEntity> TargetStatChange(this GameContext gameContext, Stats stat, int targetId)
        {
            return ((EntityIndex<GameEntity, StatKey>)gameContext.GetEntityIndex(GameEntityIndices.StatChanges))
                .GetEntities(new StatKey(targetId, stat));
        }
    }
}