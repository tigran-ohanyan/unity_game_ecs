using UnityEngine;

namespace Code.Gameplay.Common.Visuals.Enchants
{
  public class EnchantVisuals : MonoBehaviour
  {
    public Renderer Renderer;

    [Header("Freeze")]
    public Color FreezeColor = new Color32(56, 163, 190, 255);
    public float FreezeOutlineSize = 3;
    public float FreezeOutlineSmoothness = 8;

    [Header("Poison")]
    public Color PoisonColor = new Color32(56, 163, 190, 255);
    public float PoisonColorIntensity = 0.6f;
  }
}
