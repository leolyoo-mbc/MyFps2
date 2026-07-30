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

        [SerializeField] private Transform weaponMuzzle;
        [SerializeField] private GameObject muzzleFlashPrefab;
        [SerializeField] private AudioClip shootSFX;

        [SerializeField] private float recoilForce = 0.5f;

        [SerializeField, Tooltip("총구 이동 속도")]
        private Vector3 muzzleWorldVelocity = Vector3.zero;
        [SerializeField]
        private Vector3 lastMuzzlePosition = Vector3.zero;
        [SerializeField, Tooltip("충전량")]
        private float currentCharge = 0f;
        [SerializeField, Tooltip("발사체 프리팹")]
        private ProjectileBase projectilePrefab;
        [SerializeField, Tooltip("1회 발사 시 생성되는 발사체 개수")]
        private int bulletsPerShot = 1;
        [SerializeField, Tooltip("발사각")]
        private float bulletSpreadAngle = 0f;
        #endregion

        #region Properties
        public GameObject Owner { get => owner; set => owner = value; }
        public GameObject SourcePrefab { get => sourcePrefab; set => sourcePrefab = value; }
        public bool IsWeaponActive => isWeaponActive;

        public float AimZoomRatio => aimZoomRatio;
        public Vector3 AimOffset => aimOffset;

        public CrosshairData CrosshairDefault => crosshairDefault;
        public CrosshairData CrosshairTargetInSight => crosshairTargetInSight;

        public float RecoilForce => recoilForce;
        public Vector3 MuzzleWorldVelocity => muzzleWorldVelocity;
        public float CurrentCharge => currentCharge;
        public ProjectileBase ProjectilePrefab => projectilePrefab;

        #endregion

        #region Unity Event Method
        private void Awake()
        {
            shootAudioSource = GetComponent<AudioSource>();
            currentAmmo = maxAmmo;
            lastShootTime = Time.time;
            lastMuzzlePosition = weaponMuzzle.position;
        }

        private void Update()
        {
            if (Time.deltaTime > 0)
            {
                muzzleWorldVelocity = (weaponMuzzle.position - lastMuzzlePosition) / Time.deltaTime;
            }
            lastMuzzlePosition = weaponMuzzle.position;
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

            currentAmmo -= 1f;
            lastShootTime = Time.time;
            HandleShoot();
            return true;
        }

        private void HandleShoot()
        {
            for (int i = 0; i < bulletsPerShot; i++)
            {
                Vector3 shotDirection = GetShotDirectionWithinSpead(weaponMuzzle);

                ProjectileBase projectileInstance = Instantiate(projectilePrefab, weaponMuzzle.position, Quaternion.LookRotation(shotDirection));
                projectileInstance.Shoot(this);
            }

            if (muzzleFlashPrefab != null)
            {
                GameObject muzzleFlashInstance = Instantiate(muzzleFlashPrefab, weaponMuzzle.position, weaponMuzzle.rotation, weaponMuzzle);
                Destroy(muzzleFlashInstance, 2f);
            }

            if (shootSFX != null)
            {
                shootAudioSource.PlayOneShot(shootSFX);
            }
        }

        private Vector3 GetShotDirectionWithinSpead(Transform shootTransform)
        {
            float spreadAngleRatio = bulletSpreadAngle / 180f;
            return Vector3.Slerp(shootTransform.forward, UnityEngine.Random.insideUnitSphere, spreadAngleRatio);
        }
        #endregion
    }
}
