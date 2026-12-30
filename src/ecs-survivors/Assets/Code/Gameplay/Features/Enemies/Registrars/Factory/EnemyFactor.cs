using System;
using System.Collections.Generic;
using Code.Common.Entity;
using Code.Common.Extensions;
using Code.Gameplay.Features.Armaments;
using Code.Gameplay.Features.CharecterStats;
using Code.Gameplay.Features.Effects;
using Code.Infrastructure.Identifiers;
using UnityEngine;


namespace Code.Gameplay.Features.Enemies.Registrars.Factory
{
    public class EnemyFactor : IEnemyFactory
    {
        private readonly IIdentifierService _identifierService;

        public EnemyFactor(IIdentifierService identifierService)
        {
            _identifierService = identifierService;
        }
        public GameEntity CreateEnemy(EnemyTypeId enemyTypeId, Vector3 startPosition)
        {
            switch (enemyTypeId)
            {
                case EnemyTypeId.Goblin:
                    return CreateGoblin(startPosition);
            }
            throw new Exception($"Enemy with type id: {enemyTypeId} cannot be created.");
        }

        private GameEntity CreateGoblin(Vector3 startPosition)
        {
            var baseStats = InitStats.EmptyStatsDictionary()
                    .With(x=>x[Stats.Speed] = 1)
                    .With(x=>x[Stats.MaxHp] = 3)
                    .With(x=>x[Stats.Damage] = 1)
                ;
            
            return CreateEntity.Empty()
                    .AddId(_identifierService.Next())
                    .AddEnemyTypeId(EnemyTypeId.Goblin)
                    .AddWorldPosition(startPosition)
                    .AddDirection(Vector2.zero)
                    .AddBaseStats(baseStats)
                    .AddStatsModifiers(InitStats.EmptyStatsDictionary())
                    .AddSpeed(baseStats[Stats.Speed])
                    .AddCurrentHP(baseStats[Stats.MaxHp])
                    .AddMaxHP(baseStats[Stats.MaxHp])
                    .AddEffectSetups(new List<EffectSetup>{new EffectSetup(){EffectTypeId = EffectTypeId.Damage, Value = baseStats[Stats.Damage]}})
                    .AddTargetsBuffer(new List<int>(1))
                    .AddRadius(0.3f)
                    .AddCollectTargetsInterval(0.5f)
                    .AddCollectTargetsTimer(0)
                    .AddLayerMask(CollisionLayer.Hero.AsMask())
                    .AddViewPath("Gameplay/Enemies/Goblins/Torch/goblin_torch_blue")
                    .With(x => x.isEnemy = true)
                    .With(x => x.isTurnedAlongDirection = true)
                    .With(x => x.isMovementAvialable = true)
                ;
        }
    }
}