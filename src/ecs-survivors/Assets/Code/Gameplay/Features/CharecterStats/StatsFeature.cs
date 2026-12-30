using Code.Gameplay.Features.CharecterStats.Systems;
using Code.Infrastructure.Systems;

namespace Code.Gameplay.Features.CharecterStats
{
    public class StatsFeature : Feature
    {
        public StatsFeature(ISystemFactory systemFactory)
        {
            Add(systemFactory.Create<StatChangeSystem>());
            Add(systemFactory.Create<ApplySpeedFromStatsSystem>());
        }
    }
}