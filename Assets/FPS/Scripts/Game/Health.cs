using UnityEngine;
using UnityEngine.Events;

namespace Unity.FPS.Game
{
    public class Health : MonoBehaviour
    {
        #region Variables
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float currentHealth;
        [SerializeField] private bool isDead = false;
        [SerializeField] private bool invincible = false;

        [Tooltip("위험 상태 기준 체력 비율")]
        [SerializeField] private float criticalHealthRatio = 0.3f;

        [Tooltip("데미지 입을 때 등록된 함수 호출")]
        public UnityAction<float> onDamaged;

        [Tooltip("죽을 때 등록된 함수 호출")]
        public UnityAction onDeath;

        [Tooltip("체력 회복할 때 등록된 함수 호출")]
        public UnityAction<float> onHeal;
        #endregion

        #region Property
        public float CurrentHealth => currentHealth;
        public bool Invincible => invincible;
        public float HealthRatio => currentHealth / maxHealth;
        public bool IsHealable => HealthRatio <= criticalHealthRatio;
        public bool CanPaickup => currentHealth < maxHealth;
        #endregion

        #region Unity Event Method
        private void Awake()
        {
            currentHealth = maxHealth;
        }
        #endregion

        #region Custom Method
        public bool Heal(float amount)
        {
            float beforeHealth = currentHealth;

            currentHealth += amount;
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

            float realHealAmount = currentHealth - beforeHealth;

            if (realHealAmount > 0)
            {
                onHeal?.Invoke(realHealAmount);
                return true;
            }
            return false;
        }

        public void TakeDamage(float damage, GameObject damageSource)
        {
            if (invincible) return;

            float beforeHealth = currentHealth;

            currentHealth -= damage;
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

            float realDamage = beforeHealth - currentHealth;

            if (realDamage > 0f)
            {
                onDamaged?.Invoke(realDamage);
            }

            HandleDeath();
        }

        private void HandleDeath()
        {
            if (isDead) return;

            if (currentHealth <= 0f)
            {
                isDead = true;
            }
        }
        #endregion
    }
}