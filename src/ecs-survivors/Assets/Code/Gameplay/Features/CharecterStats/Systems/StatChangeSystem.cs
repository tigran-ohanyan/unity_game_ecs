using Code.Gameplay.Common.EntityIndices;
using Entitas;

namespace Code.Gameplay.Features.CharecterStats.Systems
{
    public class StatChangeSystem : IExecuteSystem
    {
        private readonly GameContext _gameContext;
        private readonly IGroup<GameEntity> _statOwners;

        public StatChangeSystem(GameContext gameContext)
        {
            _gameContext = gameContext;
            
            _statOwners = gameContext.GetGroup(
                GameMatcher.AllOf(
                    GameMatcher.Id,
                    GameMatcher.BaseStats,
                    GameMatcher.StatsModifiers)
            );
        }
        public void Execute()
        {
            foreach (var statOwner in _statOwners)
            {
                foreach (var stat in statOwner.BaseStats.Keys)
                {
                    statOwner.StatsModifiers[stat] = 0;
                    foreach (var change in _gameContext.TargetStatChange(stat, statOwner.Id))
                    {
                        statOwner.StatsModifiers[stat] += change.EffectValue;
                    }
                }
            }
        }
    }
}