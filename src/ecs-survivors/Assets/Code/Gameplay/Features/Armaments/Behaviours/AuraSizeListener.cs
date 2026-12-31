using Code.Infrastructure.View;
using UnityEngine;

namespace Code.Gameplay.Features.Armaments.Behaviours
{
  public class AuraSizeListener : EntityDependant
  {
    public Transform Container;
    private float _prevRadius;

    private void Update()
    {
      if (Mathf.Abs(Entity.Radius - _prevRadius) < Mathf.Abs(_prevRadius))
        return;
      
      SetAuraScale();
    }

    private void SetAuraScale()
    {
      float scale = Entity.Radius * 2;
      Container.localScale = new Vector3(scale, scale, scale);
      
      _prevRadius = Entity.Radius;
    }
  }
}
