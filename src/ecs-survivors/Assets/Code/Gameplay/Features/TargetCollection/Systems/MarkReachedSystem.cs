using System.Collections.Generic;
using Code.Gameplay.Common.Time;
using Entitas;

namespace Code.Gameplay.Features.TargetCollection.Systems
{
  public class MarkReachedSystem : IExecuteSystem
  {
    private readonly ITimeService _time;
    private readonly IGroup<GameEntity> _entities;
    private List<GameEntity> _buffer = new List<GameEntity>(128);

    public MarkReachedSystem(GameContext game, ITimeService time)
    {
      _time = time;
      _entities = game.GetGroup(GameMatcher
        .AllOf(GameMatcher.TargetsBuffer)
        .NoneOf(GameMatcher.Reached));
    }

    public void Execute()
    {
      foreach (GameEntity entity in _entities.GetEntities(_buffer))
      {
        if (entity.TargetsBuffer.Count > 0)
        {
          entity.isReached = true;
        }
      }
    }
  }
}