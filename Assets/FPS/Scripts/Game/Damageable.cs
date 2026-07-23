using UnityEngine;

namespace Unity.FPS.Game
{

    public class Damageable : MonoBehaviour
    {
        #region Variables
        private Health health;
        #endregion

        #region Unity Event Method
        private void Awake()
        {
            if (TryGetComponent<Health>(out var health))
            {
                this.health = health;
            }
            else
            {
                health = GetComponentInParent<Health>();
            }
        }
        #endregion

        #region Custom Method
        public void InflictDamage(float damage, bool isExplosionDamage, GameObject damageSource)
        {

        }
        #endregion
    }
}
