using NUnit.Framework;
using UnityEngine;

public class PlayerAnimator:MonoBehaviour
{

    // 这里相当于是一个状态机  挂在到Player上面  通过Player的IsWalking()来判断是否在走路
    // 当Player在走路时，动画控制器会播放走路动画
    // 当Player停止走路时，动画控制器会播放站立动画

    
    private const string IS_WALKING = "IsWalking";
    [SerializeField] private Player player;
    private Animator animator;
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private  void Update()
    {
        animator.SetBool(IS_WALKING,player.IsWalking());
    }
    
}
