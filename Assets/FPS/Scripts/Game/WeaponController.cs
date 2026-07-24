using UnityEngine;

namespace Unity.FPS.Game
{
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

        private void OnEnable()
        {

        }

        private void OnDisable()
        {

        }

        private void Start()
        {

        }

        private void Update()
        {

        }

        private void LateUpdate()
        {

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
