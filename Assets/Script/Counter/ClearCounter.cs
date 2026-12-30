using UnityEngine;

public class ClearCounter : BaseCounter
{
    [SerializeField] private KitchenObjectSO kitchenObjectSO;

    public override void Interact(Player player)
    {
        if (!HasKitchenObject())
        //There is no kitchenObject here
        {
            if (player.HasKitchenObject())
            {
                // Set it down
                player.GetKitchenObject().SetKitchenObjectParent(this);
            }
            else{
                //There is no kitchenObject on the player
                Debug.Log("Nothing In your Hand");
            }
        }else{  //There is
            if(player.HasKitchenObject())
            {
                Debug.Log("Player has a kitchen object, and the counter has a kitchen object");
            }
            else
            {
                // Pick it up   
                GetKitchenObject().SetKitchenObjectParent(player);
            }
        }
    }
}

