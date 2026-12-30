using System.Collections.Generic;
using Entitas;

namespace Code.Gameplay.Features.CharecterStats
{
    [Game] public class BaseStats : IComponent { public Dictionary<Stats, float> Value; }
    [Game] public class StatsModifiers : IComponent { public Dictionary<Stats, float> Value; }
    [Game] public class StatsChange : IComponent { public Stats Value; }
}