using Code.Common.Entity;
using Code.Common.Extensions;
using Code.Infrastructure.Identifiers;
using UnityEngine;

namespace Code.Gameplay.Features.Hero.Registrars.Factory
{
    public class HeroFactory : IHeroFactory
    {
        private const float MaxHP = 100;
        private const float Speed = 2;
        private readonly IIdentifierService _identifierService;

        public HeroFactory(IIdentifierService identifierService)
        {
            _identifierService = identifierService;
        }
        
        public GameEntity CreateHero(Vector3 startPosition)
        {
            return CreateEntity.Empty()
                .AddId(_identifierService.Next())
                .AddWorldPosition(startPosition)
                .AddDirection(Vector2.zero)
                .AddSpeed(Speed)
                .AddCurrentHP(MaxHP)
                .AddMaxHP(MaxHP)
                .AddViewPath("Gameplay/Hero/hero")
                .With(x => x.isHero = true)
                .With(x => x.isTurnedAlongDirection = true)
                .With(x => x.isMovementAvialable = true)
                ;
        }
    }
}