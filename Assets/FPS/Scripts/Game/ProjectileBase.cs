using UnityEngine;
using UnityEngine.Events;

namespace Unity.FPS.Game
{
    public abstract class ProjectileBase : MonoBehaviour
    {
        #region Variables
        // 발사체 발사 시 발행할 이벤트
        public UnityAction onShoot;

        [SerializeField] private GameObject owner;
        [SerializeField] private Vector3 initialPosition;
        [SerializeField] private Vector3 initialDirection;
        [SerializeField] private Vector3 inheritedMuzzleVelocity;
        [SerializeField] private float initialCharge;
        #endregion

        #region Properties
        public GameObject Owner => owner;
        public Vector3 InitialPosition => initialPosition;
        public Vector3 InitialDirection => initialDirection;
        public Vector3 InheritedMuzzleVelocity => inheritedMuzzleVelocity;
        public float InitialCharge => initialCharge;
        #endregion

        #region Custom Methods
        public void Shoot(WeaponController weaponController)
        {
            owner = weaponController.Owner;
            initialPosition = transform.position;
            initialDirection = transform.forward;
            inheritedMuzzleVelocity = weaponController.MuzzleWorldVelocity;
            initialCharge = weaponController.CurrentCharge;

            onShoot?.Invoke();
        }
        #endregion
    }
}