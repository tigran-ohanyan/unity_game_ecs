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
    public class GarlicAuraAbilitySystem : IExecuteSystem
    {
        private readonly IArmamentsFactory _armamentsFactory;
        private readonly IGroup<GameEntity> _abilitys;
        private readonly IGroup<GameEntity> _heros;
        private List<GameEntity> _buffer = new(1);

        public GarlicAuraAbilitySystem(GameContext gameContext, IArmamentsFactory armamentsFactory)
        {
            _armamentsFactory = armamentsFactory;
            _abilitys = gameContext.GetGroup(
                GameMatcher.AllOf(GameMatcher.GarlicAuraAbility)
                    .NoneOf(GameMatcher.Active)
                );
            
            _heros = gameContext.GetGroup(
                GameMatcher.AllOf(
                    GameMatcher.Hero, 
                    GameMatcher.Id)
                );
        }
        public void Execute()
        {
            foreach (var ability in _abilitys.GetEntities(_buffer))
            {
                foreach (var hero in _heros)
                {
                    _armamentsFactory.CreateEffectAura(AbilityId.GarlicAura, hero.Id, 1);
                    ability.isActive = true;
                }
            }
        }
    }
}