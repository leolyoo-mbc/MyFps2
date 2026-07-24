using UnityEngine;

namespace Unity.FPS.Game
{
    public class Damageable : MonoBehaviour
    {
        #region Variables
        [SerializeField]
        private Health health;

        [Tooltip("Multiplier to apply to incoming damage.")]
        [SerializeField]
        private float damageMultiplier = 1f;

        [Tooltip("Self damage ratio.")]
        [SerializeField]
        private float sensibilityToSelfDamage = 0f;
        #endregion

        #region Unity Event Method
        private void Awake()
        {
            if (TryGetComponent<Health>(out var health))
            {
                this.health = health;
            }
        }

        private void Start()
        {
            if (health == null)
            {
                health = GetComponentInParent<Health>();
            }
        }
        #endregion

        #region Custom Method
        public void InflictDamage(float damage, bool isExplosionDamage, GameObject damageSource)
        {
            if (health == null)
                return;

            var totalDamage = damage;

            if (!isExplosionDamage)
            {
                totalDamage *= damageMultiplier;
            }

            if (health.gameObject == damageSource)
            {
                totalDamage *= sensibilityToSelfDamage;
            }

            health.TakeDamage(totalDamage, damageSource);
        }
        #endregion
    }
}
