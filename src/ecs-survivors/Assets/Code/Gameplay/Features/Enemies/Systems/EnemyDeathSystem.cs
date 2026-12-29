using System.Collections.Generic;
using Code.Gameplay.Features.TargetCollection;
using Entitas;

namespace Code.Gameplay.Features.Enemies.Systems
{
    public class EnemyDeathSystem : IExecuteSystem
    {
        private const float DeadAnimationTime = 2;
        private readonly IGroup<GameEntity> _enemies;
        private List<GameEntity> _buffer = new  List<GameEntity>(128);

        public EnemyDeathSystem(GameContext gameContext)
        {
            _enemies = gameContext.GetGroup(
                GameMatcher.AllOf(
                    GameMatcher.Enemy,
                    GameMatcher.Dead,
                    GameMatcher.ProcessingDeath
                    )
            );
        }
        public void Execute()
        {
            foreach (GameEntity enemy in _enemies.GetEntities(_buffer))
            {
                enemy.isMovementAvialable = false;
                enemy.isTurnedAlongDirection = false;
                enemy.RemoveTargetCollectionComponents();

                if (enemy.hasEnemyAnimator)
                {
                    enemy.EnemyAnimator.PlayDied();
                }

                enemy.ReplaceSelfDestructTimer(DeadAnimationTime);
            }
        }
    }
}