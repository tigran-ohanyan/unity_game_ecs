using Code.Gameplay.Features.Effects.Factory;
using Entitas;

namespace Code.Gameplay.Features.EffectApplication.Systems
{
  public class ApplyEffectsOnTargetsSystem : IExecuteSystem
  {
    private readonly IEffectFactory _factory;
    private readonly IGroup<GameEntity> _entities;

    public ApplyEffectsOnTargetsSystem(GameContext game, IEffectFactory factory)
    {
      _factory = factory;
      _entities = game.GetGroup(GameMatcher
        .AllOf(
          GameMatcher.TargetsBuffer,
          GameMatcher.EffectSetups));
    }
    
    public void Execute()
    {
      foreach (GameEntity entity in _entities)
      {
        foreach (int targetId in entity.TargetsBuffer)
        {
          foreach (var setup in entity.EffectSetups)
          {
            _factory.CreateEffect(setup, ProducerId(entity), targetId);
          }
        }
      }
    }

    private static int ProducerId(GameEntity entity)
    {
      return entity.hasProducerId ? entity.ProducerId : entity.Id;
    }
  }
}