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
                // There is a kitchenObject on the player, and the counter has a kitchen object
                if(player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject))
                {
                    // The player is holding a plate, try to add the ingredient to the plate
                    if (plateKitchenObject.TryAddIngredient(GetKitchenObject().GetKitchenObjectSO()))
                    {
                        GetKitchenObject().DestroySelf();    
                    }
                }
                else
                {
                    //Player is not holding a plate  Search himself
                    if(GetKitchenObject().TryGetPlate(out plateKitchenObject))
                    {
                        // The counter has a plate, try to add the ingredient to the plate
                        if(plateKitchenObject.TryAddIngredient(player.GetKitchenObject().GetKitchenObjectSO()))
                        {
                            player.GetKitchenObject().DestroySelf();    
                        }
                    }
                }
            }
           
            else
            {
                // Pick it up   
                GetKitchenObject().SetKitchenObjectParent(player);
            }
        }
    }
}


