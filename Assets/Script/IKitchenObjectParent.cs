using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public interface IKitchenObjectParent
{
    public Transform GetKitchenObjectFollowTransform();

    // Get the KitchenObject associated with this ClearCounter
    public KitchenObject GetKitchenObject();

    // Set the KitchenObject associated with this ClearCounter
    public void SetKitchenObject(KitchenObject kitchenObject);
    // Clear the KitchenObject associated with this ClearCounter
    public void ClearKitchenObject();
    
    public bool HasKitchenObject();
}