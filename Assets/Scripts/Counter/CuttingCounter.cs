using UnityEngine;
using System;
public class CuttingCounter : BaseCounter, IHasProgress
{
    // Only for Testing 
    [SerializeField] private CuttingRecipeSO[] cutKitchenObjectSOArray;
    private int cuttingProgress;

    // Event and Notification for ProgressBarUI to update the progress bar when cutting progress changes
    public event EventHandler OnCut;
    // public event EventHandler<IHasProgress.OnStateChangedEventArgs> OnStateChanged;
    public event EventHandler<IHasProgress.OnProcessChangedChangedEventArgs> OnProcessChanged;

    public override void Interact(Player player)
    {
        if (!HasKitchenObject())
        //There is no kitchenObject here
        {
            if (player.HasKitchenObject())
                {
                    if(!HasRecipeWithInput(player.GetKitchenObject().GetKitchenObjectSO()))
                    {
                        Debug.Log("This Kitchen Object cannot be cut");
                        return;
                    }
                    // Set it down
                    cuttingProgress = 0;
                    player.GetKitchenObject().SetKitchenObjectParent(this);
                    CuttingRecipeSO cuttingRecipeSO = GetCuttingRecipeSOWithInput(GetKitchenObject().GetKitchenObjectSO());
                    OnProcessChanged?.Invoke(this, new IHasProgress.OnProcessChangedChangedEventArgs
                    {
                        progressNormalized = (float) cuttingProgress / cuttingRecipeSO.cuttingProgressMax
                    });   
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
                }
                else
                {
                    // Pick it up   
                    GetKitchenObject().SetKitchenObjectParent(player);
                  OnProcessChanged?.Invoke(this, new IHasProgress.OnProcessChangedChangedEventArgs
                    {
                        progressNormalized = 0f
                    });
                }
        }
    }

    public override void InteractAlternate(Player player)
    {
        if (HasKitchenObject() && HasRecipeWithInput(GetKitchenObject().GetKitchenObjectSO()))
        {
            cuttingProgress++;
            CuttingRecipeSO cuttingProgressMax = GetCuttingRecipeSOWithInput(GetKitchenObject().GetKitchenObjectSO());
            OnProcessChanged?.Invoke(this, new IHasProgress.OnProcessChangedChangedEventArgs
            {
                progressNormalized = (float)cuttingProgress / cuttingProgressMax.cuttingProgressMax
            });
            OnCut?.Invoke(this, EventArgs.Empty);
            
            if(cuttingProgress >= cuttingProgressMax.cuttingProgressMax)
            {
                // Get the output KitchenObjectSO for the current input KitchenObjectSO
                KitchenObjectSO outputKitchenObjectSO = GetOutputForInput(GetKitchenObject().GetKitchenObjectSO());
                // Destroy the current KitchenObject
                GetKitchenObject().DestroySelf();
                // Spawn the output KitchenObject and set its parent to this CuttingCounter
                KitchenObject.SpawnKitchenObject(outputKitchenObjectSO, this);
                // Listeners for progress change event, notify them that the cutting progress has changed
            }
        }
    }

    private bool HasRecipeWithInput(KitchenObjectSO inputKitchenObjectSO)
    {
        if(GetCuttingRecipeSOWithInput(inputKitchenObjectSO) != null)
        {
            return true;
        }
        return false;  
    }
    private KitchenObjectSO GetOutputForInput(KitchenObjectSO inputKitChenObjectSO)
    {
        if(GetCuttingRecipeSOWithInput(inputKitChenObjectSO) != null)
        {
            return GetCuttingRecipeSOWithInput(inputKitChenObjectSO).output;
        }
        return null;
    }

    private CuttingRecipeSO GetCuttingRecipeSOWithInput(KitchenObjectSO inputKitchenObjectSO)
    {
        foreach (CuttingRecipeSO cuttingRecipeSO in cutKitchenObjectSOArray)
        {
            if (cuttingRecipeSO.input == inputKitchenObjectSO)
            {
                return cuttingRecipeSO;
            }
        }
        return null;
    }


}

