using System;
using Code.Common.Entity;
using Code.Common.Extensions;
using Code.Gameplay.Cameras.Provider;
using Code.Gameplay.Common;
using Code.Gameplay.Common.Time;
using Code.Gameplay.Features.Enemies.Registrars.Factory;
using Entitas;
using UnityEngine;
using Random = System.Random;

namespace Code.Gameplay.Features.Enemies.Systems
{
    public class EnemySpawnSystem : IExecuteSystem
    {
        private const float SpawnDistanceGap = 0.5f;
        private readonly ITimeService _timeService;
        private readonly IEnemyFactory _factory;
        private readonly ICameraProvider _cameraProvider;
        private readonly IGroup<GameEntity> _timer;
        private readonly IGroup<GameEntity> _heroes;

        public EnemySpawnSystem(GameContext gameContext, ITimeService timeService, IEnemyFactory factory, ICameraProvider cameraProvider)
        {
            _timeService = timeService;
            _factory = factory;
            _cameraProvider = cameraProvider;
            
            _timer = gameContext.GetGroup(GameMatcher.SpawnTimer);
            _heroes = gameContext.GetGroup(GameMatcher.AllOf(GameMatcher.Hero, GameMatcher.WorldPosition));
        }

        public void Execute()
        {
            foreach (GameEntity hero in _heroes)
            {
                foreach (var timer in _timer)
                {
                    timer.ReplaceSpawnTimer(timer.SpawnTimer - _timeService.DeltaTime);
                    if (timer.SpawnTimer <= 0)
                    {
                        timer.ReplaceSpawnTimer(GamePlayConstants.EnemySpawnTimer);
                        _factory.CreateEnemy(EnemyTypeId.Goblin, startPosition: RandomSpawnPosition(hero.WorldPosition));
                    }
                }
            }
        }

        private Vector2 RandomSpawnPosition(Vector2 heroWorldPosition)
        {
            bool startHorizonalPosition = UnityEngine.Random.Range(0, 2) == 1;

            return startHorizonalPosition
                ? HorizonalSpawnPosition(heroWorldPosition)
                : VerticalSpawnPosition(heroWorldPosition);
        }

        private Vector2 HorizonalSpawnPosition(Vector2 heroWorldPosition)
        {
            Vector2[] horizonalDirection = {Vector2.left, Vector2.right};
            Vector2 primaryDirection = horizonalDirection.PickRandom();

            float horizonalOffsetDistance = _cameraProvider.WorldScreenWidth / 2 + SpawnDistanceGap;
            float verticalOffsetDistance = UnityEngine.Random.Range(-_cameraProvider.WorldScreenHeight / 2,
                _cameraProvider.WorldScreenHeight / 2);
            
            return heroWorldPosition + primaryDirection * horizonalOffsetDistance + Vector2.up * verticalOffsetDistance;
        }
        
        private Vector2 VerticalSpawnPosition(Vector2 heroWorldPosition)
        {
            Vector2[] verticalDirection = {Vector2.up, Vector2.down};
            Vector2 primaryDirection = verticalDirection.PickRandom();

            float horizonalOffsetDistance = _cameraProvider.WorldScreenHeight / 2 + SpawnDistanceGap;
            float verticalOffsetDistance = UnityEngine.Random.Range(-_cameraProvider.WorldScreenWidth / 2,
                _cameraProvider.WorldScreenWidth / 2);
            
            return heroWorldPosition + primaryDirection * horizonalOffsetDistance + Vector2.right * verticalOffsetDistance;
        }

    }
}