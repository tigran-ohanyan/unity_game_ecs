using UnityEngine;

namespace Code.Gameplay.Common.Visuals.Enchants
{
  public class EnchantVisuals : MonoBehaviour, IEnchantVisuals
  {
    private static readonly int ColorProperty = Shader.PropertyToID("_Color");
    private static readonly int IntensityProperty = Shader.PropertyToID("_Intensity");
    private static readonly int OutlineColorProperty = Shader.PropertyToID("_OutlineColor");
    private static readonly int OutlineSizeProperty = Shader.PropertyToID("_OutlineSize");
    private static readonly int OutlineSmoothnessProperty = Shader.PropertyToID("_OutlineSmoothness");

    public Renderer Renderer;

    [Header("Freeze")]
    public Color FreezeColor = new Color32(56, 163, 190, 255);
    public float FreezeOutlineSize = 3;
    public float FreezeOutlineSmoothness = 8;

    [Header("Poison")]
    public Color PoisonColor = new Color32(80, 190, 60, 255);
    public float PoisonColorIntensity = 0.6f;

    private Material Material => Renderer.material;

    public void ApplyFreeze()
    {
      Material.SetColor(OutlineColorProperty, FreezeColor);
      Material.SetFloat(OutlineSizeProperty, FreezeOutlineSize);
      Material.SetFloat(OutlineSmoothnessProperty, FreezeOutlineSmoothness);
    }

    public void UnapplyFreeze() =>
      Material.SetFloat(OutlineSizeProperty, 0);

    public void ApplyPoison()
    {
      Material.SetColor(ColorProperty, PoisonColor);
      Material.SetFloat(IntensityProperty, PoisonColorIntensity);
    }

    public void UnapplyPoison() =>
      Material.SetFloat(IntensityProperty, 0);
  }
}
