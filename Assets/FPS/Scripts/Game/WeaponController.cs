using System;
using UnityEngine;

namespace Unity.FPS.Game
{
    [System.Serializable]
    public struct CrosshairData
    {
        public Sprite CrosshairSprite;
        public float CrosshairSize;
        public Color CrosshairColor;

    }

    [RequireComponent(typeof(AudioSource))]
    public class WeaponController : MonoBehaviour
    {
        public enum ShootType
        {
            Manual,
            Automatic,
            Charge,
            Sniper,
        }

        #region Variables
        [SerializeField] private GameObject weaponRoot;

        [SerializeField, Tooltip("무기 주인")]
        private GameObject owner;

        [SerializeField, Tooltip("무기를 생성한 프리팹")]
        private GameObject sourcePrefab;

        [SerializeField, Tooltip("무기 활성화 여부")]
        private bool isWeaponActive = false;

        [SerializeField] private AudioSource shootAudioSource;
        [SerializeField] private AudioClip switchWeaponSFX;

        [SerializeField, Tooltip("기본 크로스헤어 데이터")]
        private CrosshairData crosshairDefault;

        [SerializeField, Tooltip("타겟을 바라보고 있을 때의 크로스헤어 데이터")]
        private CrosshairData crosshairTargetInSight;

        [SerializeField, Tooltip("조준시 줌 비율"), Range(0, 1)]
        private float aimZoomRatio = 1f;
        [SerializeField, Tooltip("조준 위치 이동시 무기별 위치 조정값")]
        private Vector3 aimOffset = Vector3.zero;

        [SerializeField] private ShootType shootType = ShootType.Manual;

        [SerializeField] private float maxAmmo = 8f;
        [SerializeField] private float currentAmmo = 0f;

        [SerializeField] private float shootInterval = 0.5f;
        [SerializeField] private float lastShootTime = 0f;
        #endregion

        #region Properties
        public GameObject Owner { get => owner; set => owner = value; }
        public GameObject SourcePrefab { get => sourcePrefab; set => sourcePrefab = value; }
        public bool IsWeaponActive => isWeaponActive;

        public float AimZoomRatio => aimZoomRatio;
        public Vector3 AimOffset => aimOffset;

        public CrosshairData CrosshairDefault => crosshairDefault;
        public CrosshairData CrosshairTargetInSight => crosshairTargetInSight;


        #endregion

        #region Unity Event Method
        private void Awake()
        {
            shootAudioSource = GetComponent<AudioSource>();
            currentAmmo = maxAmmo;
            lastShootTime = Time.time;
        }
        #endregion

        #region Custom Method
        public void ShowWeapon(bool show)
        {
            weaponRoot.SetActive(show);
            if (show && switchWeaponSFX != null)
            {
                shootAudioSource.PlayOneShot(switchWeaponSFX);
            }
            isWeaponActive = show;
        }

        public bool HandleShootInputs(bool inputDown, bool inputHeld, bool inputReleased)
        {
            switch (shootType)
            {
                case ShootType.Manual:
                    if (inputDown)
                    {
                        return TryShoot();
                    }
                    break;
                case ShootType.Automatic:
                    if (inputHeld)
                    {
                        return TryShoot();
                    }
                    break;
                case ShootType.Charge:
                    break;
                case ShootType.Sniper:
                    break;
            }
            return false;
        }

        private bool TryShoot()
        {
            if (currentAmmo <= 0) return false;
            if (Time.time - lastShootTime < shootInterval) return false;

            Debug.Log($"{this.name} 발사!");
            currentAmmo -= 1f;
            lastShootTime = Time.time;
            HandleShoot();
            return true;
        }

        private void HandleShoot()
        {

        }
        #endregion
    }
}
