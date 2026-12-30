using UnityEngine;

public class BaseCounter : MonoBehaviour , IKitchenObjectParent
{
    [SerializeField] private KitchenObject kitChenObject;
    [SerializeField] private Transform counterTopPoint;
    //protected  Only the derived class can access the kitChenObject


    public virtual void Interact(Player player)
    {
        Debug.LogError("BaseCounter Interact");
    }
    
    public virtual void InteractAlternate(Player player)
    {
        Debug.LogError("BaseCounter InteractAlternate");
    }
    
    public Transform GetKitchenObjectFollowTransform()
    {
        // counter position  
        return counterTopPoint;
    }
    // Get the KitchenObject associated with this ClearCounter
    public KitchenObject GetKitchenObject()
    {
        return kitChenObject;
    }

    // Set the KitchenObject associated with this ClearCounter
    public void SetKitchenObject(KitchenObject kitchenObject)
    {
        this.kitChenObject = kitchenObject;
    }
    // Clear the KitchenObject associated with this ClearCounter
    public void ClearKitchenObject()
    {
        kitChenObject = null;
    }
    
    public bool HasKitchenObject()
    {
        return kitChenObject != null;
    }


}
