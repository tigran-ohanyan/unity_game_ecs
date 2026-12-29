using System;
using System.Collections.Generic;
using Entitas;

namespace Code.Gameplay.Features.Enemies.Systems
{
    public class FinalizeEnemyDeathProcessing : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _enemies;
        private List<GameEntity> _buffer = new  List<GameEntity>(128);

        public FinalizeEnemyDeathProcessing(GameContext gameContext)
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
                enemy.isProcessingDeath = false;
            }
        }
    }
}