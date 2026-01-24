using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// 射击系统类，负责玩家射击机制
    /// </summary>
    public class ShootingSystem : MonoBehaviour
    {
        [SerializeField] private GameObject bulletPrefab;
        [SerializeField] private Transform firePoint;
        [SerializeField] private float bulletSpeed = 10f;
        [SerializeField] private float fireRate = 0.5f;
        [SerializeField] private float bulletLifeTime = 2f;
        [SerializeField] private int damage = 10;
        
        private float nextFireTime = 0f;
        private bool canShoot = true;
        
        private void Update()
        {
            HandleShootingInput();
        }
        
        /// <summary>
        /// 处理射击输入
        /// </summary>
        private void HandleShootingInput()
        {
            if (Input.GetButtonDown("Fire1") && CanShoot())
            {
                Shoot();
            }
        }
        
        /// <summary>
        /// 检查是否可以射击
        /// </summary>
        /// <returns>是否可以射击</returns>
        private bool CanShoot()
        {
            if (Time.time >= nextFireTime)
            {
                nextFireTime = Time.time + fireRate;
                return true;
            }
            return false;
        }
        
        /// <summary>
        /// 执行射击操作
        /// </summary>
        private void Shoot()
        {
            if (bulletPrefab == null || firePoint == null)
            {
                Debug.LogError("Bullet prefab or fire point is not assigned!");
                return;
            }
            
            // 创建子弹
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            Bullet bulletComponent = bullet.GetComponent<Bullet>();
            
            if (bulletComponent != null)
            {
                bulletComponent.Setup(damage, transform.root.gameObject);
            }
            
            // 设置子弹速度
            Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
            if (bulletRb != null)
            {
                bulletRb.velocity = firePoint.right * bulletSpeed;
            }
            
            // 设置子弹生命周期
            Destroy(bullet, bulletLifeTime);
            
            // 播放射击音效和动画
            // TODO: 添加射击音效和动画
        }
        
        /// <summary>
        /// 设置射击参数
        /// </summary>
        /// <param name="newFireRate">新的射击速率</param>
        /// <param name="newDamage">新的伤害值</param>
        /// <param name="newBulletSpeed">新的子弹速度</param>
        public void SetShootingParams(float newFireRate, int newDamage, float newBulletSpeed)
        {
            fireRate = newFireRate;
            damage = newDamage;
            bulletSpeed = newBulletSpeed;
        }
        
        /// <summary>
        /// 设置是否可以射击
        /// </summary>
        /// <param name="canShoot">是否可以射击</param>
        public void SetCanShoot(bool canShoot)
        {
            this.canShoot = canShoot;
        }
        
        /// <summary>
        /// 获取当前射击速率
        /// </summary>
        /// <returns>射击速率</returns>
        public float GetFireRate()
        {
            return fireRate;
        }
        
        /// <summary>
        /// 获取当前伤害值
        /// </summary>
        /// <returns>伤害值</returns>
        public int GetDamage()
        {
            return damage;
        }
    }
    
    /// <summary>
    /// 子弹类，负责子弹的碰撞检测和伤害处理
    /// </summary>
    public class Bullet : MonoBehaviour
    {
        private int damage;
        private GameObject owner;
        
        /// <summary>
        /// 设置子弹参数
        /// </summary>
        /// <param name="bulletDamage">伤害值</param>
        /// <param name="bulletOwner">子弹所有者</param>
        public void Setup(int bulletDamage, GameObject bulletOwner)
        {
            damage = bulletDamage;
            owner = bulletOwner;
        }
        
        private void OnTriggerEnter2D(Collider2D collision)
        {
            // 忽略所有者
            if (collision.gameObject == owner || collision.transform.root.gameObject == owner)
            {
                return;
            }
            
            // 检测敌人
            if (collision.TryGetComponent(out HealthSystem healthSystem))
            {
                healthSystem.TakeDamage(damage, owner);
            }
            
            // 销毁子弹
            Destroy(gameObject);
        }
    }
}