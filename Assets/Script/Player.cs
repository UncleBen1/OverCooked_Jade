using System;
using UnityEngine;

public class Player : MonoBehaviour ,IKitchenObjectParent
{



    // Only Player class can access the instance of the Player class   || Everywhere can access the instance of the Player class
    // Only Announed
    public static Player Instance { get; private set; }  // Singleton pattern for the Player class
    private void Awake()
    {
        Instance = this;
    }

    // Create
    public static Player instanceField;
    // Find
    public static Player GetInstanceField()
    {
        return instanceField;
    }
    // Assignment
    public static void SetInstanceField(Player instanceField)
    {
        Player.instanceField = instanceField;
    }

    [SerializeField] private float speed  = 7f;
    [SerializeField] private bool isWalking = false;
    [SerializeField] private GameInput gameInput;
    // use mask to filter the collision detection
    [SerializeField] private LayerMask CountertLayerMask;

    [SerializeField] private Transform kitchenObjectHoldPoint;

    // Player class needs to know what kind of kitchen object it is holding, so we need to add a reference to the KitchenObject class in the Player class
    private KitchenObject kitChenObject;

    // That means an event
    public event EventHandler<OnSelectedCounterChangedEventArgs> OnSelectedCounterChanged;
    // Event arguments for the selected counter change event
    public  class OnSelectedCounterChangedEventArgs : EventArgs
    {
        public BaseCounter selectedCounter;
    }

    private Vector3 lastInteractDir;
    // the workdesk 
    private BaseCounter selectedCounter;
    private void Start()
    {
        gameInput.OnInteractAction += GameInput_OnInteractAction;
        gameInput.OnInteractAlternateAction += GameInput_OnInteractAlternateAction;
    }

    private void GameInput_OnInteractAlternateAction(object sender, EventArgs e)
    {
        if(selectedCounter != null)
        {
            // Call the InteractAlternate method of the selected counter
            selectedCounter.InteractAlternate(this);
        }
    }

    private void GameInput_OnInteractAction(object sender, System.EventArgs e)
    {
        // collision size 
        float  interactionDistance = 2f;
        // check the collision detection
        if(Physics.Raycast(transform.position,lastInteractDir,out RaycastHit hitInfo, interactionDistance, CountertLayerMask))
        {
            // Do something when the raycast hits an object    Get the component of the object that was hit by the raycast
            if(hitInfo.transform.TryGetComponent(out BaseCounter baseCounter))
            {
                //  Use the Interact method of the BaseCounter component
                // BaseCounter 
                selectedCounter.Interact(this);
            }
        }
    }
    private void HandleMovement()
    {
         // 输入 不应该由角色获取 角色只是体现
        Vector2 inputVector = gameInput.GetMovementInputNormalized();
        // // 只在平面进行操作
        Vector3 moveVector = new Vector3(inputVector.x, 0f, inputVector.y);
        // Detect the last direction the player is moving in, if the player is moving then update the lastInteractDir
        if (moveVector != Vector3.zero)
        {
            lastInteractDir = moveVector;
        }

        float playerRadius = 0.7f;
        // Collapse the moveVector to the ground plane  location reaction(direction) maxdistrance
        // bool canMove = !Physics.Raycast(transform.position,moveVector,playerSize);
        // CapsuleCast   the way cast collision detection  the way cast collision detection
        float playerHeight = 2f;
        float moveDistance = moveVector.magnitude * Time.deltaTime * speed;
        // As you can see CaptsuleCase is a function that needs a start point and an end point, the size of the capsule direction and the spped
        // if the player send W+D at the mean time the player will be stocked  -- first move detect
        bool canMove = !Physics.CapsuleCast(transform.position,transform.position + Vector3.up * playerHeight, playerRadius, moveVector,moveDistance);

        if (!canMove)
        {
            // if the player can't move 
            // get the moveVector x 
            Vector3  moveX = new Vector3(moveVector.x, 0f, 0f).normalized;
            // judge weather they can move？
            canMove = moveX != Vector3.zero && !Physics.CapsuleCast(transform.position,transform.position + Vector3.up * playerHeight, playerRadius, moveX,moveDistance);
            // What are they doing？ I can't understand it.
            if (Mathf.Abs(moveVector.x) > 0.5f && canMove)
            {
                // Reaction move  (try x)
                
                moveVector = moveX;
            }else{
                // get the moveVector z (try z)  
                Vector3  moveZ = new Vector3(0f, 0f, moveVector.z).normalized;
                canMove = moveZ != Vector3.zero && !Physics.CapsuleCast(transform.position,transform.position + Vector3.up * playerHeight, playerRadius, moveZ,moveDistance);
                if (Mathf.Abs(moveVector.z) > 0.5f && canMove)
                {
                    moveVector = moveZ;
                }else{
                    // If neither x nor z movement is possible, the player cannot move
                    canMove = false;
                }
            }

        } 

        if (canMove)
        {
            transform.position += moveVector * Time.deltaTime * speed;
        }
        // // 如果连个相等就是True 不等就是False
        isWalking = moveVector != Vector3.zero;
        // // 两个向量中的插值。
        transform.forward = Vector3.Slerp(transform.forward,moveVector,Time.deltaTime * speed);
        
        
    }
    // Singleton pattern
    private void HandleInteractions()
    {
        
        // check the collision detection
        float  interactionDistance = 2f;
        if(Physics.Raycast(transform.position,lastInteractDir,out RaycastHit hitInfo, interactionDistance, CountertLayerMask))
        {
            if(hitInfo.transform.TryGetComponent(out BaseCounter baseCounter)){
                SetSelectedCounter(baseCounter);
            }
            else
            {
                SetSelectedCounter(null);
            }
        }
        else
        {
            SetSelectedCounter(null);
        }
    }
// To handle interaction with objects

    private void Update()
    {
       HandleMovement();
       HandleInteractions();
    }
     public bool IsWalking()
    {
        return isWalking;
    }

    // This method is used to set the selected counter from outside the Player class
    private void SetSelectedCounter(BaseCounter selectedCounter)
    {
        // If the selected counter is the same as the current selected counter, do nothing
        if(this.selectedCounter == selectedCounter)
        {
            return;
        }
        // Configure the selected counter and send the event to the outside world
        this.selectedCounter = selectedCounter;
        // send the event to the outside world  if there is a listener then send the event
        OnSelectedCounterChanged?.Invoke(this, new OnSelectedCounterChangedEventArgs { selectedCounter = selectedCounter });
    }

    public Transform GetKitchenObjectFollowTransform()
    {
        // counter position
        return kitchenObjectHoldPoint;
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
