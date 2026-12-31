using Code.Gameplay.Common.Time;
using Entitas;

namespace Code.Gameplay.Features.Movement.Systems
{
  public class OrbitCenterFollowSystem : IExecuteSystem
  {
    private readonly ITimeService _time;
    private readonly IGroup<GameEntity> _orbitsCenters;
    private readonly IGroup<GameEntity> _targets;

    public OrbitCenterFollowSystem(GameContext gameContext, ITimeService time)
    {
      _time = time;
      _orbitsCenters = gameContext.GetGroup(GameMatcher
        .AllOf(
          GameMatcher.OrbitCenterPosition,
          GameMatcher.OrbitCenterFollowTarget
          ));
      
      _targets = gameContext.GetGroup(GameMatcher
        .AllOf(
          GameMatcher.Id,
          GameMatcher.WorldPosition
        ));
    }
    
    public void Execute()
    {
      foreach (var orbitCenter in _orbitsCenters)
      {
        foreach (var target in _targets)
        {
          if (orbitCenter.OrbitCenterFollowTarget == target.Id)
          {
            orbitCenter.ReplaceOrbitCenterPosition(target.WorldPosition);
          }
        }
      }
    }
  }
}