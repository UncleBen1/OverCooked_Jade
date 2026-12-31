using UnityEngine;
using UnityEngine.UI;

public class PlateIconSingalUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    public void SetKitchenObjectSO(KitchenObjectSO kitchenObjectSO)
    {
        iconImage.sprite = kitchenObjectSO.sprite;
    }
}
