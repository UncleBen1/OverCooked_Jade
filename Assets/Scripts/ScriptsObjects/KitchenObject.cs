using UnityEngine;
using System;
using System.Collections.Generic;

public class KitchenObject : MonoBehaviour
{
    [SerializeField] private KitchenObjectSO kitchenObjectSO;

    private IKitchenObjectParent kitchenObjectParent;
    // they need to konw what kind of kitchen object it is
    public KitchenObjectSO GetKitchenObjectSO()
    {
        return kitchenObjectSO;
    }
    // Set the ClearCounter that this KitchenObject is associated with  ？？  where to set the object
    public void SetKitchenObjectParent(IKitchenObjectParent kitchenObjectParent)
    {
        // If this KitchenObject is already associated with a ClearCounter, clear the association with the previous ClearCounter
        if(this.kitchenObjectParent != null)
        {
            // Clear the KitchenObject reference in the previous ClearCounter 
            this.kitchenObjectParent.ClearKitchenObject();
        }
        // Set association with the new ClearCounter
        this.kitchenObjectParent = kitchenObjectParent;

        if(kitchenObjectParent.HasKitchenObject())
        {
            Debug.LogError("ClearCounter already has a KitchenObject!");
        }
        // Add this
        kitchenObjectParent.SetKitchenObject(this);

        // New Counter position    Obj
        transform.parent = kitchenObjectParent.GetKitchenObjectFollowTransform(); 
        transform.localPosition = Vector3.zero; 
    }
    public IKitchenObjectParent GetKitchenObjectParent()
    {
        return kitchenObjectParent;
    }
    
    public void DestroySelf()
    {
        kitchenObjectParent.ClearKitchenObject();
        Destroy(gameObject);
    }

    // Create a static method to spawn a KitchenObject from a KitchenObjectSO and set its parent to a specified IKitchenObjectParent
    public static  KitchenObject SpawnKitchenObject(KitchenObjectSO kitchenObjectSO, IKitchenObjectParent kitchenObjectParent)
    {
          
            Transform kitchenObjectTransform = Instantiate(kitchenObjectSO.prefab);
            // Set the ClearCounter for the newly instantiated KitchenObject to this ClearCounter
            KitchenObject kitchenObject = kitchenObjectTransform.GetComponent<KitchenObject>();
            kitchenObject.SetKitchenObjectParent(kitchenObjectParent);
            
        return kitchenObject;
    }

// out need return a value, so we need to use out keyword to return a value
    public bool TryGetPlate(out PlateKitchenObject plateKitchenObject)
    {
        if(this is PlateKitchenObject)
        {
            plateKitchenObject = this as PlateKitchenObject;
            return true;
        }
        else
        {
            plateKitchenObject = null;
            return false;
        }
    }


}
