using Code.Gameplay.Features.Abilities;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Code.Gameplay.Features.LevelUp.Behaviours
{
  public class AbilityCard : MonoBehaviour
  {
    public AbilityId Id;
    public Image Icon;
    public TextMeshProUGUI Description;
    public Button SelectCardButton;
    public GameObject Stamp;
  }
}
