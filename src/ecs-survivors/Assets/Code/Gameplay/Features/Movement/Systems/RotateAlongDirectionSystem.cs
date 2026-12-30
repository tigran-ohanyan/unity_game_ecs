using Entitas;
using UnityEngine;

namespace Code.Gameplay.Features.Movement.Systems
{
    public class RotateAlongDirectionSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _entitys;

        public RotateAlongDirectionSystem(GameContext game)
        {
            _entitys = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.Transform,
                    GameMatcher.Direction,
                    GameMatcher.RotationAlignmentByDirection));
        }

        public void Execute()
        {
            foreach (GameEntity entity in _entitys)
            {
                if (entity.Direction.sqrMagnitude < 0.01f)
                    continue;
                
                float angle = Mathf.Atan2(entity.Direction.x, entity.Direction.y) * Mathf.Rad2Deg;
                entity.Transform.rotation = Quaternion.Euler(0, 0, angle);
            }
        }
    }
}