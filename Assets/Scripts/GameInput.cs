using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    // 我们之间生成的输入系统
    private PlayerInputSystem playerInputSystem;
    public event EventHandler OnInteractAction;
    public event EventHandler OnInteractAlternateAction;
    private void Awake()
    {
        playerInputSystem = new PlayerInputSystem();
        // 这一句话意思是自Map其中我们那个Player的Enable方法
        playerInputSystem.Player.Enable();
        playerInputSystem.Player.Interact.performed += Interact_performed;

        // Single Action for InteractAlternate
        playerInputSystem.Player.InteractAlternate.performed += InteractAlternate_performed;
    }

    private void InteractAlternate_performed(InputAction.CallbackContext context)
    {
        OnInteractAlternateAction?.Invoke(this, EventArgs.Empty);
    }

    private void Interact_performed(InputAction.CallbackContext context)
    {
        // wheather empty or not  if it is empty then do nothing   ||  invoke the event
        OnInteractAction?.Invoke(this, EventArgs.Empty);
    }

    // 这里主要是获取输入
    public Vector2 GetMovementInputNormalized()
    {
        // 这里主要是找到Move这个Action 然后读取它的值 读取的值是一个Vector2
        return playerInputSystem.Player.Move.ReadValue<Vector2>();
    }

    private void OnDestroy()
    {
        playerInputSystem.Player.Interact.performed -= Interact_performed;
        playerInputSystem.Player.InteractAlternate.performed -= InteractAlternate_performed;
        playerInputSystem.Player.Disable();
        playerInputSystem.Dispose();
    }
}
