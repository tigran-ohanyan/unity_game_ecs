using System.Collections.Generic;
using System.Linq;
using Code.Common.Extensions;
using Code.Gameplay.Features.Armaments.Factory;
using Code.Gameplay.Features.Cooldowns;
using Code.Gameplay.StaticData;
using Entitas;
using UnityEngine;

namespace Code.Gameplay.Features.Abilities.Systems
{
    public class VegetableBoltAbilitySystem : IExecuteSystem
    {
        private readonly IStaticDataService _staticDataService;
        private readonly IArmamentsFactory _armamentsFactory;
        private readonly IGroup<GameEntity> _abilitys;
        private readonly IGroup<GameEntity> _hero;
        private readonly IGroup<GameEntity> _enemies;
        private List<GameEntity> _buffer = new(1);

        public VegetableBoltAbilitySystem(GameContext gameContext, IStaticDataService staticDataService, IArmamentsFactory armamentsFactory)
        {
            _staticDataService = staticDataService;
            _armamentsFactory = armamentsFactory;
            _abilitys = gameContext.GetGroup(
                GameMatcher.AllOf(GameMatcher.VegetableBoltAbility, GameMatcher.CooldownUp));

            _hero = gameContext.GetGroup(GameMatcher.AllOf(GameMatcher.Hero, GameMatcher.WorldPosition));
            _enemies = gameContext.GetGroup(GameMatcher.AllOf(GameMatcher.Enemy, GameMatcher.WorldPosition));
        }
        public void Execute()
        {
            foreach (var ability in _abilitys.GetEntities(_buffer))
            {
                foreach (var hero in _hero)
                {
                    GameEntity target = FirstAvailableTarget();
                    if (target == null)
                        continue;

                    _armamentsFactory
                        .CreateVegetableBolt(1, hero.WorldPosition)
                        .AddProducerId(hero.Id)
                        .With(x=>x.isMoving = true)
                        .ReplaceDirection((target.WorldPosition - hero.WorldPosition).normalized);
                    
                    ability.PutOnCooldown(_staticDataService.GetAbilityLevel(AbilityId.VegetableBolt, 1).Cooldown);
                }
            }
        }

        private GameEntity FirstAvailableTarget()
        {
            return _enemies.AsEnumerable().FirstOrDefault(x => !x.isDead);
        }
    }
}