using UnityEngine;

namespace Code.Gameplay.Common.Visuals.StatusVisuals
{
  public class StatusVisuals : MonoBehaviour
  {
    public Renderer Renderer;
    public Animator Animator;

    [Header("Freeze")]
    public Color FreezeColor = new Color32(56, 163, 190, 255);
    public float FreezeOutlineSize = 3;
    public float FreezeOutlineSmoothness = 8;

    [Header("Poison")]
    public Color PoisonColor = new Color32(56, 163, 190, 255);
    public float PoisonColorIntensity = 0.6f;
  }
}
