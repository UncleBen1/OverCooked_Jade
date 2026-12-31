using System.Collections.Generic;
using UnityEngine;
using System;
public class PlateKitchenObject : KitchenObject
{

    public event EventHandler<OnIngrdientAddedEventArgs> OnIngredientAdded;
    public class OnIngrdientAddedEventArgs : EventArgs
    {
        public KitchenObjectSO kitchenObjectSO;
    }

    [SerializeField] private List<KitchenObjectSO> validKitchenObjectSOList;
    private List<KitchenObjectSO> kitchenObjectSOList;
    
    private void Awake()
    {
        kitchenObjectSOList = new List<KitchenObjectSO>();
    }
    public bool TryAddIngredient(KitchenObjectSO kitchenObjectSO)
    {
        if (!validKitchenObjectSOList.Contains(kitchenObjectSO))
        {
            return false;
        }
        if (kitchenObjectSOList.Contains(kitchenObjectSO))
            {
                return false;
            }
            else
            {
                kitchenObjectSOList.Add(kitchenObjectSO);
                // Invoke the OnIngrdientAdded event to notify listeners that an ingredient has been added
                OnIngredientAdded?.Invoke(this, new OnIngrdientAddedEventArgs
                {
                    kitchenObjectSO = kitchenObjectSO
                });
                return true;
            }
    }    
    public List<KitchenObjectSO> GetKitchenObjectSOList()
    {
       return kitchenObjectSOList;
    }
}
