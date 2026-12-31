using UnityEngine;
using System.Collections.Generic;
using System;

public class DeliveryMamager : MonoBehaviour
{
    public event EventHandler OnRecipeSpawned;
    public event EventHandler OnRecipeCompleted;


    public static DeliveryMamager Instance { get; private set; }

    [SerializeField] private RecipeListSO recipeListSO;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private List<RecipeSO> waitingRecipeSOList;

    private float spawnRecipeTimer;
    private float spawnRecipeTimerMax = 4f;
    private int waitingRecipeMax = 4;

    private void Awake()
    {
        Instance = this;
        waitingRecipeSOList = new List<RecipeSO>();
    }



    public void Update()
    {
        spawnRecipeTimer -= Time.deltaTime;
        if(spawnRecipeTimer <= 0f)
        {
            spawnRecipeTimer = spawnRecipeTimerMax;
            if(waitingRecipeSOList.Count < waitingRecipeMax)
            {
                RecipeSO waitingRecipeSO = recipeListSO.recipeSOList[UnityEngine.Random.Range(0, recipeListSO.recipeSOList.Count)];
                Debug.Log(waitingRecipeSO.recipeName);
                waitingRecipeSOList.Add(waitingRecipeSO);
                OnRecipeSpawned?.Invoke(this, EventArgs.Empty);
            }
            
        }
    }

//waitingRecipeSOList
//RecipeSO  -- waitingRecipeSO
    public void DeliveryRecipe(PlateKitchenObject plateKitchenObject){
    for(int i=0;i<waitingRecipeSOList.Count;i++){
            //Get The List 
        RecipeSO waitingRecipeSO=waitingRecipeSOList[i];
        //一个是属性 、 一个是方法
            if(waitingRecipeSO.kitchenObjectSOList.Count==plateKitchenObject.GetKitchenObjectSOList().Count){
                bool plateContentsMatchRecipe = true;
                    foreach(KitchenObjectSO recipeKitchenObjectSO in waitingRecipeSO.kitchenObjectSOList){
                        bool ingredientFound= false;
                        foreach(KitchenObjectSO plateKitchenObjectSO in plateKitchenObject.GetKitchenObjectSOList()){
                            if(plateKitchenObjectSO == recipeKitchenObjectSO){
                                ingredientFound= true;
                                break;
                            }
                        }
                        if(!ingredientFound){
                            plateContentsMatchRecipe= false;
                            break;
                        }
                    }
                if(plateContentsMatchRecipe){
                        // Player delivered the correct recipe
                        Debug.Log("Player delivered the correct recipe");
                        waitingRecipeSOList.RemoveAt(i);
                        OnRecipeCompleted?.Invoke(this, EventArgs.Empty);
                        return ;
                }
            } 
        }
    }

    public List<RecipeSO> GetWaitingRecipeSOList()
    {
        return waitingRecipeSOList;
    }

}


