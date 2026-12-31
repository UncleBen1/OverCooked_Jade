using System;
using UnityEngine;

public class DeliverManagerUI : MonoBehaviour
{
    [SerializeField] private Transform container;
    [SerializeField] private Transform recipeTemplate;

    private void Start()
    {
        DeliveryMamager.Instance.OnRecipeSpawned += DeliveryMamager_OnRecipeSpawned;
        DeliveryMamager.Instance.OnRecipeCompleted += DeliveryMamager_OnRecipeCompleted;
        UpdateVisual();
    }
    private void Awake()
    {
        recipeTemplate.gameObject.SetActive(false);
    }

    private void DeliveryMamager_OnRecipeCompleted(object sender, EventArgs e)
    {
        UpdateVisual();
    }

    private void DeliveryMamager_OnRecipeSpawned(object sender, EventArgs e)
    {
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        foreach (Transform child in container)
        {
            if (child == recipeTemplate) continue;
            Destroy(child.gameObject);
        }
        foreach (RecipeSO recipeSO in DeliveryMamager.Instance.GetWaitingRecipeSOList())
        {
            Transform recipeTransform = Instantiate(recipeTemplate, container);
            recipeTransform.gameObject.SetActive(true);
            recipeTransform.GetComponent<DeliverManagerSingalUI>().SetRecipeName(recipeSO);
        }
    }
}
