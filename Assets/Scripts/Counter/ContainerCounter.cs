using UnityEngine;
using System;

public class ContainerCounter : BaseCounter
{
    public event EventHandler OnPlayerGrabbedObject;
    [SerializeField] private KitchenObjectSO kitchenObjectSO;

    public override void Interact(Player player)
    {
        // Detect player do not have a kitchen object
        if (!player.HasKitchenObject())
        {
            // Instantiate the prefab associated with the KitchenObjectSO at the counterTopPoint position and rotation
            
            KitchenObject.SpawnKitchenObject(kitchenObjectSO, player);
            // Invoke the OnPlayerGrabbedObject event to notify listeners that the player has grabbed an object
            OnPlayerGrabbedObject?.Invoke(this, EventArgs.Empty);
        }
    }

}
