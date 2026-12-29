using Code.Common.Entity;
using Code.Gameplay.Common;
using Entitas;

namespace Code.Gameplay.Features.Enemies.Systems
{
    public class InitializeEnemySpawnTimer : IInitializeSystem
    {
        
        public void Initialize()
        {
            CreateEntity.Empty().AddSpawnTimer(GamePlayConstants.EnemySpawnTimer);
        }

    }
}