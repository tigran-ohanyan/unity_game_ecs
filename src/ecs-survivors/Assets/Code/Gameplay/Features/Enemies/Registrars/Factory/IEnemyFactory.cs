using UnityEngine;

namespace Code.Gameplay.Features.Enemies.Registrars.Factory
{
    public interface IEnemyFactory
    {
        GameEntity CreateEnemy(EnemyTypeId enemyTypeId, Vector3 startPosition);
    }
}