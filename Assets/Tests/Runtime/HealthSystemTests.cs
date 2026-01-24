using UnityEngine;
using NUnit.Framework;
using Game.Core;

namespace Game.Tests.Runtime
{
    /// <summary>
    /// HealthSystem测试类，验证伤害处理、治疗和死亡逻辑
    /// </summary>
    public class HealthSystemTests
    {
        private GameObject testObject;
        private HealthSystem healthSystem;
        private bool deathEventTriggered;
        private int healthChangedCount;
        private int damageTakenCount;
        
        [SetUp]
        public void SetUp()
        {
            // 创建测试对象
            testObject = new GameObject("TestObject");
            
            // 添加HealthSystem组件
            healthSystem = testObject.AddComponent<HealthSystem>();
            
            // 重置事件计数器
            deathEventTriggered = false;
            healthChangedCount = 0;
            damageTakenCount = 0;
            
            // 注册事件监听器
            healthSystem.OnDeath += () => deathEventTriggered = true;
            healthSystem.OnHealthChanged += (current, max) => healthChangedCount++;
            healthSystem.OnDamageTaken += () => damageTakenCount++;
        }
        
        [TearDown]
        public void TearDown()
        {
            // 销毁测试对象
            Object.DestroyImmediate(testObject);
        }
        
        /// <summary>
        /// 测试初始生命值是否正确
        /// </summary>
        [Test]
        public void TestInitialHealth()
        {
            // Arrange
            int expectedMaxHealth = 100;
            
            // Act
            int currentHealth = healthSystem.GetCurrentHealth();
            int maxHealth = healthSystem.GetMaxHealth();
            
            // Assert
            Assert.AreEqual(expectedMaxHealth, currentHealth, "初始生命值不正确");
            Assert.AreEqual(expectedMaxHealth, maxHealth, "最大生命值不正确");
        }
        
        /// <summary>
        /// 测试伤害处理
        /// </summary>
        [Test]
        public void TestTakeDamage()
        {
            // Arrange
            int initialHealth = healthSystem.GetCurrentHealth();
            int damageAmount = 20;
            int expectedHealth = initialHealth - damageAmount;
            
            // Act
            healthSystem.TakeDamage(damageAmount);
            int actualHealth = healthSystem.GetCurrentHealth();
            
            // Assert
            Assert.AreEqual(expectedHealth, actualHealth, "伤害处理不正确");
            Assert.AreEqual(1, healthChangedCount, "生命值变化事件未触发");
            Assert.AreEqual(1, damageTakenCount, "伤害接收事件未触发");
            Assert.IsFalse(deathEventTriggered, "死亡事件不应触发");
        }
        
        /// <summary>
        /// 测试治疗功能
        /// </summary>
        [Test]
        public void TestHeal()
        {
            // Arrange
            int initialHealth = healthSystem.GetCurrentHealth();
            int damageAmount = 30;
            int healAmount = 25;
            int expectedHealth = initialHealth - damageAmount + healAmount;
            
            // Act
            healthSystem.TakeDamage(damageAmount);
            healthSystem.Heal(healAmount);
            int actualHealth = healthSystem.GetCurrentHealth();
            
            // Assert
            Assert.AreEqual(expectedHealth, actualHealth, "治疗功能不正确");
            Assert.AreEqual(2, healthChangedCount, "生命值变化事件触发次数不正确");
        }
        
        /// <summary>
        /// 测试最大生命值限制
        /// </summary>
        [Test]
        public void TestMaxHealthLimit()
        {
            // Arrange
            int maxHealth = healthSystem.GetMaxHealth();
            int damageAmount = 20;
            int healAmount = 50; // 超过当前缺失生命值
            int expectedHealth = maxHealth;
            
            // Act
            healthSystem.TakeDamage(damageAmount);
            healthSystem.Heal(healAmount);
            int actualHealth = healthSystem.GetCurrentHealth();
            
            // Assert
            Assert.AreEqual(expectedHealth, actualHealth, "生命值不应超过最大值");
        }
        
        /// <summary>
        /// 测试死亡逻辑
        /// </summary>
        [Test]
        public void TestDeath()
        {
            // Arrange
            int initialHealth = healthSystem.GetCurrentHealth();
            int fatalDamage = initialHealth + 10; // 致命伤害
            
            // Act
            healthSystem.TakeDamage(fatalDamage);
            bool isDead = healthSystem.IsDead();
            int currentHealth = healthSystem.GetCurrentHealth();
            
            // Assert
            Assert.IsTrue(isDead, "角色应死亡");
            Assert.AreEqual(0, currentHealth, "死亡后生命值应为0");
            Assert.IsTrue(deathEventTriggered, "死亡事件应触发");
        }
        
        /// <summary>
        /// 测试无敌状态
        /// </summary>
        [Test]
        public void TestInvulnerability()
        {
            // Arrange
            int initialHealth = healthSystem.GetCurrentHealth();
            int damageAmount = 20;
            
            // Act
            healthSystem.SetInvulnerable(true);
            healthSystem.TakeDamage(damageAmount);
            int actualHealth = healthSystem.GetCurrentHealth();
            
            // Assert
            Assert.AreEqual(initialHealth, actualHealth, "无敌状态下不应受到伤害");
            Assert.AreEqual(0, damageTakenCount, "伤害接收事件不应触发");
        }
        
        /// <summary>
        /// 测试生命值重置
        /// </summary>
        [Test]
        public void TestResetHealth()
        {
            // Arrange
            int maxHealth = healthSystem.GetMaxHealth();
            int fatalDamage = maxHealth + 10;
            
            // Act
            healthSystem.TakeDamage(fatalDamage); // 导致死亡
            healthSystem.ResetHealth(); // 重置生命值
            
            // Assert
            Assert.IsFalse(healthSystem.IsDead(), "重置后角色应存活");
            Assert.AreEqual(maxHealth, healthSystem.GetCurrentHealth(), "重置后生命值应为最大值");
        }
        
        /// <summary>
        /// 测试设置最大生命值
        /// </summary>
        [Test]
        public void TestSetMaxHealth()
        {
            // Arrange
            int newMaxHealth = 200;
            
            // Act
            healthSystem.SetMaxHealth(newMaxHealth);
            int actualMaxHealth = healthSystem.GetMaxHealth();
            int actualCurrentHealth = healthSystem.GetCurrentHealth();
            
            // Assert
            Assert.AreEqual(newMaxHealth, actualMaxHealth, "最大生命值设置不正确");
            Assert.AreEqual(newMaxHealth, actualCurrentHealth, "当前生命值应等于新的最大生命值");
        }
    }
}