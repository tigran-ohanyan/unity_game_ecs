using System;
using Code.Common.Entity;
using Code.Common.Extensions;
using Code.Gameplay.Features.Enchants;
using Code.Infrastructure.Identifiers;

namespace Code.Gameplay.Features.Statuses.Factory
{
    public class StatusFactory : IStatusFactory
    {
        private readonly IIdentifierService _identifierService;

        public StatusFactory(IIdentifierService identifierService)
        {
            _identifierService = identifierService;
        }

        public GameEntity CreateStatus(StatusSetup statusSetup, int producerId, int targetId)
        {
            GameEntity status;
            switch (statusSetup.StatusTypeId)
            {
                case StatusTypeId.Poison:
                    status = CreatePoisonStatus(statusSetup, producerId, targetId);
                    break;
                case StatusTypeId.Freeze:
                    status = CreateFreezeStatus(statusSetup, producerId, targetId);
                    break;
                case StatusTypeId.PoisonEnchant:
                    status = CreatePoisonEnchantStatus(statusSetup, producerId, targetId);
                    break;
                case StatusTypeId.ExplosiveEnchant:
                    status = CreateExplosiveEnchantStatus(statusSetup, producerId, targetId);
                    break;
                default:
                    throw new Exception("Status not found");
            }

            status
                .With(x => x.AddDuration(statusSetup.Duration), when: statusSetup.Duration > 0)
                .With(x => x.AddTimeLeft(statusSetup.Duration), when: statusSetup.Duration > 0)
                .With(x => x.AddPeriod(statusSetup.Period), when: statusSetup.Period > 0)
                .With(x => x.AddTimerSinceLastTick(0), when: statusSetup.Period > 0)
                ;

            return status;
        }
        
        private GameEntity CreatePoisonStatus(StatusSetup statusSetup, int producerId, int targetId)
        {
            return CreateEntity.Empty()
                .AddId(_identifierService.Next())
                .AddStatusTypeId(StatusTypeId.Poison)
                .AddEnchantTypeId(EnchantTypeId.PoisonArmaments)
                .AddEffectValue(statusSetup.Value)
                .AddProducerId(producerId)
                .AddTargetId(targetId)
                .With(x=> x.isStatus = true)
                .With(x=> x.isPoison = true)
                ;
        }
        
        private GameEntity CreateFreezeStatus(StatusSetup statusSetup, int producerId, int targetId)
        {
            return CreateEntity.Empty()
                    .AddId(_identifierService.Next())
                    .AddStatusTypeId(StatusTypeId.Freeze)
                    .AddEffectValue(statusSetup.Value)
                    .AddProducerId(producerId)
                    .AddTargetId(targetId)
                    .With(x=> x.isStatus = true)
                    .With(x=> x.isFreeze = true)
                ;
        }
        private GameEntity CreatePoisonEnchantStatus(StatusSetup statusSetup, int producerId, int targetId)
        {
            return CreateEntity.Empty()
                    .AddId(_identifierService.Next())
                    .AddStatusTypeId(StatusTypeId.PoisonEnchant)
                    .AddEnchantTypeId(EnchantTypeId.PoisonArmaments)
                    .AddEffectValue(statusSetup.Value)
                    .AddProducerId(producerId)
                    .AddTargetId(targetId)
                    .With(x=> x.isStatus = true)
                    .With(x=> x.isPoisonEnchant = true)
                ;
        }
        
        private GameEntity CreateExplosiveEnchantStatus(StatusSetup statusSetup, int producerId, int targetId)
        {
            return CreateEntity.Empty()
                    .AddId(_identifierService.Next())
                    .AddStatusTypeId(StatusTypeId.ExplosiveEnchant)
                    .AddEnchantTypeId(EnchantTypeId.ExplosiveArmaments)
                    .AddEffectValue(statusSetup.Value)
                    .AddProducerId(producerId)
                    .AddTargetId(targetId)
                    .With(x=> x.isStatus = true)
                    .With(x=> x.isExplosiveEnchant = true)
                ;
        }
    }
}