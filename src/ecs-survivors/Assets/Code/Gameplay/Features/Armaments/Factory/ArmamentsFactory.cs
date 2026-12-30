using System.Collections.Generic;
using Code.Common.Entity;
using Code.Common.Extensions;
using Code.Gameplay.Features.Abilities;
using Code.Gameplay.StaticData;
using Code.Infrastructure.Identifiers;
using UnityEngine;

namespace Code.Gameplay.Features.Armaments.Factory
{
    public class ArmamentsFactory : IArmamentsFactory
    {
        private readonly IIdentifierService _identifierService;
        private readonly IStaticDataService _staticDataService;

        public ArmamentsFactory(IIdentifierService identifierService, IStaticDataService staticDataService)
        {
            _identifierService = identifierService;
            _staticDataService = staticDataService;
        }

        public GameEntity CreateVegetableBolt(int level, Vector3 position)
        {
            var abilityLevel = _staticDataService.GetAbilityLevel(AbilityId.VegetableBolt, level);
            var setup = abilityLevel.ProjectileSetup;

            return CreateEntity.Empty()
                    .AddId(_identifierService.Next())
                    .With(x => x.isArmament = true)
                    .AddViewPrefab(abilityLevel.ViewPrefab)
                    .AddWorldPosition(position)
                    .AddSpeed(setup.Speed)
                    .AddEffectSetups(abilityLevel.EffectSetups)
                    .AddStatusSetups(abilityLevel.StatusSetups)
                    .AddRadius(setup.ContactRadius)
                    .AddTargetsBuffer(new List<int>(16))
                    .AddProcessedTargets(new List<int>(16))
                    .AddTargetLimit(setup.Pierce)
                    .AddLayerMask(CollisionLayer.Enemy.AsMask())
                    .With(x=> x.isMovementAvialable = true)
                    .With(x=> x.isReadyToCollectTargets = true)
                    .With(x=> x.isCollectionTargetContinuously = true)
                    .AddSelfDestructTimer(setup.Lifetime)
                ;
        }
    }
}