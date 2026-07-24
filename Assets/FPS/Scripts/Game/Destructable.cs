using UnityEngine;

namespace Unity.FPS.Game
{
    public class Destructable : MonoBehaviour
    {
        #region Variables
        [SerializeField]
        Health health;

        [SerializeField, Tooltip("파괴될 때까지의 시간")]
        private float delayDestroyTime = 2f;
        #endregion

        #region Unity Event Method
        private void Awake()
        {
            health = GetComponent<Health>();
        }

        private void OnEnable()
        {
            health.onDamaged += OnDamaged;
            health.onDeath += OnDie;
        }

        private void OnDisable()
        {
            health.onDamaged -= OnDamaged;
            health.onDeath -= OnDie;
        }
        #endregion

        #region Custom Method.
        private void OnDamaged(float damage)
        {
            Debug.Log($"{damage} 데미지를 입었습니다.");
        }

        private void OnDie()
        {
            if (delayDestroyTime > 0)
            {
                Destroy(this.gameObject, delayDestroyTime);
            }
            else
            {
                Destroy(this.gameObject);
            }
        }
        #endregion
    }
}
