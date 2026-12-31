using Code.Infrastructure.Systems;

namespace Code.Gameplay.Features.Armaments
{
    public class ArmamentsFeature : Feature
    {
        public ArmamentsFeature(ISystemFactory systemFactory)
        {
            Add(systemFactory.Create<MarkProcessedOnTargetLimitExceededSystem>());
            Add(systemFactory.Create<FinalizeProcessedArmamentsSystem>());
            Add(systemFactory.Create<FollowProducerSystem>());
        }
    }
}