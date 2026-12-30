using System.Linq;
using Code.Common.Extensions;
using Code.Gameplay.Common.EntityIndices;
using Code.Gameplay.Features.Statuses.Factory;

namespace Code.Gameplay.Features.Statuses.Applier
{
    public class StatusApplier : IStatusApplier
    {
        private readonly IStatusFactory _statusFactory;
        private readonly GameContext _gameContext;

        public StatusApplier(IStatusFactory statusFactory, GameContext gameContext)
        {
            _statusFactory = statusFactory;
            _gameContext = gameContext;
        }
        public GameEntity ApplyStatus(StatusSetup setup, int producerId, int targetId)
        {
            GameEntity status = _gameContext.TargetStatusesOfType(setup.StatusTypeId, targetId)
                .FirstOrDefault(x => !x.isUnapplied);
            if (status != null)
                return status.ReplaceTimeLeft(setup.Duration);
            else
                return _statusFactory.CreateStatus(setup, producerId, targetId)
                    .With(x=> x.isApplied = true);
        }
    }
}