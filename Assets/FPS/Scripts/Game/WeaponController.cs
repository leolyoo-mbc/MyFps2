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
        #endregion

        #region Properties
        public GameObject Owner { get => owner; set => owner = value; }
        public GameObject SourcePrefab { get => sourcePrefab; set => sourcePrefab = value; }
        public bool IsWeaponActive => isWeaponActive;
        #endregion

        #region Unity Event Method
        private void Awake()
        {
            shootAudioSource = GetComponent<AudioSource>();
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
        #endregion
    }
}
