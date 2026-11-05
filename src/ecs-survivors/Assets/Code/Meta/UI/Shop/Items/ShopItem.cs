using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Code.Meta.UI.Shop.Items
{
  public class ShopItem : MonoBehaviour
  {
    public ShopItemId Id;
    public Image Icon;
    public TextMeshProUGUI Price;
    public TextMeshProUGUI Duration;
    public TextMeshProUGUI Boost;
    public Button BuyButton;
    public CanvasGroup CanvasGroup;
    public Color EnoughColor;
    public Color NotEnoughColor;
  }
}
