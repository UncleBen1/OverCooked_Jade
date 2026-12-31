using System;
using UnityEngine;

public class PlateCompleteVisual : MonoBehaviour
{
    [Serializable]
    public struct KitchenObjectSO_GameObjectPair
    {
        public KitchenObjectSO kitchenObjectSO;
        public GameObject gameObject;
    }

    [SerializeField] private PlateKitchenObject plateKitchenObject;
    [SerializeField] private KitchenObjectSO_GameObjectPair[] kitchenObjectSOGameObjectArray;

    private void Start()
    {
        plateKitchenObject.OnIngredientAdded += PlateKitchenObject_OnIngredientAdded;
        foreach (KitchenObjectSO_GameObjectPair kitchenObjectSOGameObjectPair in kitchenObjectSOGameObjectArray)
        {
            kitchenObjectSOGameObjectPair.gameObject.SetActive(false);
        }
    }

    private void PlateKitchenObject_OnIngredientAdded(object sender, PlateKitchenObject.OnIngrdientAddedEventArgs e)
    {
        foreach (KitchenObjectSO_GameObjectPair kitchenObjectSOGameObjectPair in kitchenObjectSOGameObjectArray)
        {
            if (kitchenObjectSOGameObjectPair.kitchenObjectSO == e.kitchenObjectSO)
            {
                kitchenObjectSOGameObjectPair.gameObject.SetActive(true);
            }
        }
    }
}
