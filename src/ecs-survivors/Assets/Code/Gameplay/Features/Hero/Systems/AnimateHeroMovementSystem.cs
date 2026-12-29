using System;
using Code.Common.Extensions;
using Entitas;

namespace Code.Gameplay.Features.Hero.Systems
{
  public class AnimateHeroMovementSystem : IExecuteSystem
  {
    private readonly IGroup<GameEntity> _heroes;

    public AnimateHeroMovementSystem(GameContext game)
    {
      _heroes = game.GetGroup(GameMatcher
        .AllOf(
          GameMatcher.Hero,
          GameMatcher.HeroAnimator,
          GameMatcher.Direction,
          GameMatcher.SpriteRenderer));
    }
    
    public void Execute()
    {
      foreach (GameEntity hero in _heroes)
      {
        AnimateMovement(hero);
        TurnAlongDriection(hero);
      }
    }

    private void TurnAlongDriection(GameEntity hero)
    {
      hero.SpriteRenderer.transform.SetScaleX(MathF.Abs(hero.SpriteRenderer.transform.localScale.x) * FaceDirection(hero));
    }

    private float FaceDirection(GameEntity hero)
    {
      return hero.Direction.x < 0 ? -1 : 1;
    }

    private void AnimateMovement(GameEntity hero)
    {
      if (hero.isMoving)
      {
        hero.HeroAnimator.PlayMove();
      }
      else
      {
        hero.HeroAnimator.PlayIdle();
      }
    }
  }
}