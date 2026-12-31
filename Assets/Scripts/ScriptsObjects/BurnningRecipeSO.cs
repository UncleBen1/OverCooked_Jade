using UnityEngine;

[CreateAssetMenu(fileName = "BurnningRecipeSO", menuName = "Scriptable Objects/BurnningRecipeSO")]
public class BurnningRecipeSO : ScriptableObject
{
    public KitchenObjectSO input;
    public KitchenObjectSO output;
    public float burnningTimerMax;
}
