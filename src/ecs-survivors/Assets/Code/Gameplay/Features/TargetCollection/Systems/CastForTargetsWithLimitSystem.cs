using System;
using System.Collections.Generic;
using System.Linq;
using Code.Gameplay.Common.Physics;
using Entitas;

namespace Code.Gameplay.Features.TargetCollection.Systems
{
    public class CastForTargetsWithLimitSystem : IExecuteSystem, ITearDownSystem
    {
        private readonly IPhysicsService _physicsService;
        private readonly IGroup<GameEntity> _ready;
        private readonly List<GameEntity> _buffer = new List<GameEntity>(64);
        private GameEntity[] _targetCastBuffer = new GameEntity[128];

        public CastForTargetsWithLimitSystem(GameContext game, IPhysicsService physicsService)
        {
            _physicsService = physicsService;
            _ready = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.ReadyToCollectTargets,
                    GameMatcher.TargetsBuffer,
                    GameMatcher.WorldPosition,
                    GameMatcher.Radius,
                    GameMatcher.TargetLimit,
                    GameMatcher.ProcessedTargets,
                    GameMatcher.LayerMask));
        }

        
        public void TearDown()
        {
            _targetCastBuffer = null;
        }
        public void Execute()
        {
            foreach (GameEntity entity in _ready.GetEntities(_buffer))
            {
                int targetCount = TargetCountInRadius(entity);
                for (int i = 0; i < targetCount; i++)
                {
                    if (entity.ProcessedTargets.Count >= entity.TargetLimit)
                        break;

                    GameEntity target = _targetCastBuffer[i];
                    if (target.isDead || IsAlreadyProcessed(entity, target.Id))
                        continue;

                    entity.TargetsBuffer.Add(target.Id);
                    entity.ProcessedTargets.Add(target.Id);
                }
        
                if(entity.isCollectionTargetContinuously == false)
                    entity.isReadyToCollectTargets = false;
            }
        }

        private bool IsAlreadyProcessed(GameEntity entity, int targetId)
        {
            return entity.ProcessedTargets.Contains(targetId);
        }

        private int TargetCountInRadius(GameEntity entity)
        {
            return _physicsService.CircleCastNonAlloc(entity.WorldPosition, entity.Radius, entity.LayerMask, _targetCastBuffer);
        }

    }
}