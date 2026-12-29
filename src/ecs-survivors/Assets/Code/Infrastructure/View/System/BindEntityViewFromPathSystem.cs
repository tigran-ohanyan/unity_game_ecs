using System.Collections.Generic;
using Code.Infrastructure.View.System.Factory;
using Entitas;

namespace Code.Infrastructure.View.System
{
    public class BindEntityViewFromPathSystem : IExecuteSystem
    {
        private readonly IEntityViewFactory _entityViewFactory;
        private readonly IGroup<GameEntity> _entitys;
        private readonly List<GameEntity> _buffer = new List<GameEntity>(32);

        public BindEntityViewFromPathSystem(GameContext gameContext, IEntityViewFactory entityViewFactory)
        {
            _entityViewFactory = entityViewFactory;
            _entitys = gameContext.GetGroup(GameMatcher.AllOf(GameMatcher.ViewPath).NoneOf(GameMatcher.View));
        }
        public void Execute()
        {
            foreach (var entity in _entitys.GetEntities(_buffer))
            {
                _entityViewFactory.CreateViewForEntity(entity);
            }
        }
    }
}