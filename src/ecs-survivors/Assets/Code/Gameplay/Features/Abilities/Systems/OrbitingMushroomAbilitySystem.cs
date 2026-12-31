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
    public class OrbitingMushroomAbilitySystem : IExecuteSystem
    {
        private readonly IStaticDataService _staticDataService;
        private readonly IArmamentsFactory _armamentsFactory;
        private readonly IGroup<GameEntity> _abilitys;
        private readonly IGroup<GameEntity> _hero;
        private List<GameEntity> _buffer = new(1);

        public OrbitingMushroomAbilitySystem(GameContext gameContext, IStaticDataService staticDataService, IArmamentsFactory armamentsFactory)
        {
            _staticDataService = staticDataService;
            _armamentsFactory = armamentsFactory;
            
            _abilitys = gameContext.GetGroup(
                GameMatcher.AllOf(GameMatcher.OrbitingMushroomAbility, GameMatcher.CooldownUp));
            _hero = gameContext.GetGroup(GameMatcher.AllOf(GameMatcher.Hero, GameMatcher.WorldPosition));
        }
        public void Execute()
        {
            foreach (var ability in _abilitys.GetEntities(_buffer))
            {
                foreach (var hero in _hero)
                {
                    var abilityLevel = _staticDataService.GetAbilityLevel(AbilityId.OrbitingMushroom, 1);
                    var projectileCount = abilityLevel.ProjectileSetup.ProjectileCount;

                    for (int i = 0; i < projectileCount; i++)
                    {
                        var phase = (2 * Mathf.PI * i) / projectileCount;
                        CreateProjectile(hero, phase, 1);
                    }
                    ability.PutOnCooldown(abilityLevel.Cooldown);
                }
            }
        }

        private void CreateProjectile(GameEntity hero, float phase, int level)
        {
            _armamentsFactory.CreateMushroom(level, hero.WorldPosition + Vector2.up, phase)
                    .AddOrbitCenterPosition(hero.WorldPosition)
                    .AddOrbitCenterFollowTarget(hero.Id)
                    .isMoving = true
                ;
        }
    }
}