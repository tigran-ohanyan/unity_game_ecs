using System.Collections.Generic;
using System.Linq;
using Code.Gameplay.Common.Physics;
using Entitas;

namespace Code.Gameplay.Features.TargetCollection.Systems
{
  public class CastForTargetsSystem : IExecuteSystem
  {
    private readonly IPhysicsService _physicsService;
    private readonly IGroup<GameEntity> _ready;
    private readonly List<GameEntity> _buffer = new List<GameEntity>(64);

    public CastForTargetsSystem(GameContext game, IPhysicsService physicsService)
    {
      _physicsService = physicsService;
      _ready = game.GetGroup(GameMatcher
        .AllOf(
          GameMatcher.ReadyToCollectTargets,
          GameMatcher.TargetsBuffer,
          GameMatcher.WorldPosition,
          GameMatcher.Radius,
          GameMatcher.LayerMask)
        .NoneOf(GameMatcher.TargetLimit));
    }

    public void Execute()
    {
      foreach (GameEntity entity in _ready.GetEntities(_buffer))
      {
        entity.TargetsBuffer.AddRange(TargetsInRadius(entity));
        
        if(entity.isCollectionTargetContinuously == false)
          entity.isReadyToCollectTargets = false;
      }
    }

    private IEnumerable<int> TargetsInRadius(GameEntity entity)
    {
      return _physicsService.CircleCast(entity.WorldPosition, entity.Radius, entity.LayerMask)
        .Where(x => !x.isDead)
        .Select(x => x.Id);
    }
  }
}