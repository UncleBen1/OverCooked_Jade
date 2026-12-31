using UnityEngine;
using System;

public class StoveCounter : BaseCounter ,IHasProgress
{
    public event EventHandler<IHasProgress.OnProcessChangedChangedEventArgs> OnProcessChanged;
    public class OnStateChangedEventArgs : EventArgs
    {
        public State state;
    }
    // limited to 4 states
    public enum State
    {
        Idle,
        Frying,
        Fried,
        Burned,
    }

    

    [SerializeField] private FryingRecipeSO[] fryingRecipeSOArray;
    [SerializeField] private BurnningRecipeSO[] burnningRecipeSOArray;
    private float fryingTimer;
    private float burningTimer;

    private State state;
    private FryingRecipeSO fryingRecipeSO;
    private BurnningRecipeSO burnningRecipeSO;


    private void Update()
    {
        if (HasKitchenObject())
        {
            // Get the FryingRecipeSO for the current KitchenObject
           switch(state)
            {
                case State.Idle:
                    break;
                case State.Frying:
                    fryingTimer += Time.deltaTime;
                    OnProcessChanged?.Invoke(this, new IHasProgress.OnProcessChangedChangedEventArgs { progressNormalized = fryingTimer / fryingRecipeSO.fryingTimerMax });
                    if(fryingTimer > fryingRecipeSO.fryingTimerMax)
                    {
                        // Destroy the current KitchenObject
                        GetKitchenObject().DestroySelf();
                        // Spawn the output KitchenObject and set its parent to this StoveCounter
                        KitchenObject.SpawnKitchenObject(fryingRecipeSO.output, this);
                        state = State.Fried;
                        burningTimer=0f;
                        // Get the BurnningRecipeSO for the current KitchenObject
                        burnningRecipeSO = GetBurnningRecipeSOWithInput(GetKitchenObject().GetKitchenObjectSO());
                       
                    }
                    
                    break;
                case State.Fried:
                    burningTimer += Time.deltaTime;
                    OnProcessChanged?.Invoke(this, new IHasProgress.OnProcessChangedChangedEventArgs { progressNormalized = burningTimer / burnningRecipeSO.burnningTimerMax });
                    if(burningTimer > burnningRecipeSO.burnningTimerMax)
                    {
                        // Destroy the current KitchenObject
                        GetKitchenObject().DestroySelf();
                        // Spawn the output KitchenObject and set its parent to this StoveCounter
                        KitchenObject.SpawnKitchenObject(burnningRecipeSO.output, this);
                        state = State.Burned;
                    }
                    break;
                case State.Burned:
                    Debug.Log("The food is burned!");
                    break;
            }
        }
    }
    public override void Interact(Player player)
    {
        if (!HasKitchenObject())
        //There is no kitchenObject here
        {
            if (player.HasKitchenObject())
                {
                        // There is a kitchenObject on the player
                    if (HasRecipeWithInput(player.GetKitchenObject().GetKitchenObjectSO()))
                        {
                            // The kitchenObject on the player has a recipe
                            player.GetKitchenObject().SetKitchenObjectParent(this);
                            fryingRecipeSO = GetFryingRecipeSOWithInput(GetKitchenObject().GetKitchenObjectSO());
                            state = State.Frying;
                            fryingTimer = 0f;
                            OnProcessChanged?.Invoke(this, new IHasProgress.OnProcessChangedChangedEventArgs { progressNormalized = fryingTimer / fryingRecipeSO.fryingTimerMax });
                        }            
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
                            state = State.Idle;
                            OnProcessChanged?.Invoke(this, new IHasProgress.OnProcessChangedChangedEventArgs { progressNormalized = 0f });
                        }
                    }

                }
                else
                {
                    // Pick it up and the state clear   
                    GetKitchenObject().SetKitchenObjectParent(player);
                    state = State.Idle;
                    OnProcessChanged?.Invoke(this, new IHasProgress.OnProcessChangedChangedEventArgs { progressNormalized = 0f });
                }
        }
    }

    private bool HasRecipeWithInput(KitchenObjectSO inputKitchenObjectSO)
    {
        if(GetFryingRecipeSOWithInput(inputKitchenObjectSO) != null)
        {
            return true;
        }
        return false;  
    }
    private KitchenObjectSO GetOutputForInput(KitchenObjectSO inputKitChenObjectSO)
    {
        if(GetFryingRecipeSOWithInput(inputKitChenObjectSO) != null)
        {
            return GetFryingRecipeSOWithInput(inputKitChenObjectSO).output;
        }
        return null;
    }

    private FryingRecipeSO GetFryingRecipeSOWithInput(KitchenObjectSO inputKitchenObjectSO)
    {
        foreach (FryingRecipeSO fryingRecipeSO in fryingRecipeSOArray)
        {
            if (fryingRecipeSO.input == inputKitchenObjectSO)
            {
                return fryingRecipeSO;
            }
        }
        return null;
    }

        private BurnningRecipeSO GetBurnningRecipeSOWithInput(KitchenObjectSO inputKitchenObjectSO)
    {
        foreach (BurnningRecipeSO burnningRecipeSO in burnningRecipeSOArray)
        {
            if (burnningRecipeSO.input == inputKitchenObjectSO)
            {
                return burnningRecipeSO;
            }
        }
        return null;
    }
    
}
