using System.Collections.Generic;
using Code.Gameplay.Features.Statuses;
using Code.Gameplay.StaticData;
using Entitas;

namespace Code.Gameplay.Features.Enchants.Systems
{
    public class PoisonEnchantSystem : IExecuteSystem
    {
        private readonly IStaticDataService _staticDataService;
        private readonly IGroup<GameEntity> _enchants;
        private readonly IGroup<GameEntity> _armaments;
        private List<GameEntity> _buffer = new List<GameEntity>(32);

        public PoisonEnchantSystem(GameContext gameContext, IStaticDataService staticDataService)
        {
            _staticDataService = staticDataService;
            _enchants = gameContext.GetGroup(
                GameMatcher.AllOf(
                    GameMatcher.EnchantTypeId,
                    GameMatcher.PoisonEnchant,
                    GameMatcher.ProducerId
                )
                );
            
            _armaments = gameContext.GetGroup(
                GameMatcher.AllOf(
                    GameMatcher.Armament,
                    GameMatcher.ProducerId
                )
                .NoneOf(GameMatcher.PoisonEnchant)
            );
        }
        public void Execute()
        {
            foreach (var enchant in _enchants)
            {
                foreach (var armament in _armaments.GetEntities(_buffer))
                {
                    if (enchant.ProducerId == armament.ProducerId)
                    {
                        var statusSetups = armament.hasStatusSetups
                            ? new List<StatusSetup>(armament.StatusSetups)
                            : new List<StatusSetup>();

                        statusSetups.AddRange(_staticDataService.GetEnchantConfig(EnchantTypeId.PoisonArmaments).StatusSetups);
                        armament.ReplaceStatusSetups(statusSetups);
                        armament.isPoisonEnchant = true;
                    }
                }
            }
        }
    }
}