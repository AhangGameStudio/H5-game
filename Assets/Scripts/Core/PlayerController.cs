using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// 玩家控制器类，负责玩家角色的移动和旋转
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float rotateSpeed = 10f;
        
        private Rigidbody2D rb;
        private Vector2 moveDirection;
        private bool isMoving = false;
        
        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }
        
        private void Update()
        {
            HandleInput();
            UpdateAnimation();
        }
        
        private void FixedUpdate()
        {
            MovePlayer();
        }
        
        /// <summary>
        /// 处理玩家输入
        /// </summary>
        private void HandleInput()
        {
            // 键盘输入
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");
            
            moveDirection = new Vector2(horizontal, vertical).normalized;
            isMoving = moveDirection.magnitude > 0.1f;
            
            // 处理移动方向旋转
            if (isMoving)
            {
                float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
                Quaternion targetRotation = Quaternion.Euler(0, 0, angle - 90);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
            }
        }
        
        /// <summary>
        /// 移动玩家角色
        /// </summary>
        private void MovePlayer()
        {
            rb.velocity = moveDirection * moveSpeed;
        }
        
        /// <summary>
        /// 更新玩家动画
        /// </summary>
        private void UpdateAnimation()
        {
            // TODO: 实现动画更新逻辑
        }
        
        /// <summary>
        /// 设置玩家移动速度
        /// </summary>
        /// <param name="speed">新的移动速度</param>
        public void SetMoveSpeed(float speed)
        {
            moveSpeed = speed;
        }
        
        /// <summary>
        /// 获取当前移动方向
        /// </summary>
        /// <returns>移动方向向量</returns>
        public Vector2 GetMoveDirection()
        {
            return moveDirection;
        }
        
        /// <summary>
        /// 检查玩家是否正在移动
        /// </summary>
        /// <returns>是否正在移动</returns>
        public bool IsMoving()
        {
            return isMoving;
        }
    }
}