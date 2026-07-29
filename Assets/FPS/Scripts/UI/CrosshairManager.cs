using Unity.FPS.Game;
using Unity.FPS.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace Unity.FPS.UI
{
    public class CrosshairManager : MonoBehaviour
    {
        #region Variables
        public Image crosshairImage;            //UI 이미지
        public Sprite nullCrosshairSprite;      //데이터 없을때 보여지는 스프라이트

        //참조
        private PlayerWeaponManager weaponManager;

        //무기 교체 연출
        [SerializeField] private float crosshairUpdateshrpness = 5f;  //Lerp 계수

        [SerializeField] private RectTransform crosshairRectTransform;                 //UI RectTransform

        [SerializeField] private CrosshairData crosshairDefalut;                       //평소에 보여지는 크로스헤어
        [SerializeField] private CrosshairData crosshairTarget;                        //타겟팅 되었을때 보여지는 크로스 헤어

        [SerializeField] private CrosshairData crosshairCurrent;                       //현재 화면에 보여지는 크로스헤어

        [SerializeField] private bool wasPointingAtEnemy;                              //적 포착 순간 또는 적 잃어버리는 순간을 계산하기 위한 변수
        #endregion

        #region Unity Event Method
        private void Awake()
        {
            //참조
            weaponManager = GameObject.FindFirstObjectByType<PlayerWeaponManager>();
            crosshairRectTransform = crosshairImage.GetComponent<RectTransform>();
        }

        private void Start()
        {
            //현재 액티브 무기로 크로스 헤어 교체
            OnWeaponChanged(weaponManager.GetActiveWeapon());
        }

        private void OnEnable()
        {
            //무기 교체 이벤트 함수에 등록
            weaponManager.OnSwitchToWeapon += OnWeaponChanged;
        }

        private void OnDisable()
        {
            //무기 교체 이벤트 함수에 해제
            weaponManager.OnSwitchToWeapon -= OnWeaponChanged;
        }

        private void Update()
        {
            //크로스 헤어 보여주기
            UpdateCrosshairPointAtEnemy(false);

            //was변수 저장 - 동기화
            wasPointingAtEnemy = weaponManager.IsPointingAtEnemy;
        }
        #endregion

        #region Custom Method
        //크로스 헤어 보여주기 : force = true 강제로 보여주기
        private void UpdateCrosshairPointAtEnemy(bool force)
        {
            //크로스헤어 데이터 체크
            if (crosshairDefalut.CrosshairSprite == null)
                return;

            //적을 포착하는 순간
            if ((force == true || wasPointingAtEnemy == false) && weaponManager.IsPointingAtEnemy == true)
            {
                crosshairCurrent = crosshairTarget;
                crosshairImage.sprite = crosshairCurrent.CrosshairSprite;
            }
            //적을 놓치는 순간
            else if ((force == true || wasPointingAtEnemy == true) && weaponManager.IsPointingAtEnemy == false)
            {
                crosshairCurrent = crosshairDefalut;
                crosshairImage.sprite = crosshairCurrent.CrosshairSprite;
            }

            //Lerp 변경
            crosshairImage.color = Color.Lerp(crosshairImage.color,
                crosshairCurrent.CrosshairColor, crosshairUpdateshrpness * Time.deltaTime);
            crosshairRectTransform.sizeDelta = Mathf.Lerp(crosshairRectTransform.sizeDelta.x,
                crosshairCurrent.CrosshairSize, crosshairUpdateshrpness * Time.deltaTime) * Vector2.one;

        }

        //무기 교체시 호출 되는 함수
        private void OnWeaponChanged(WeaponController newWeapon)
        {
            //newWeapon 체크
            if (newWeapon == null)
            {
                if (nullCrosshairSprite)
                {
                    crosshairImage.sprite = nullCrosshairSprite;
                }
                else
                {
                    crosshairImage.enabled = false;
                }
            }
            else //새로운 무기가 들어오면
            {
                crosshairImage.enabled = true;
                crosshairDefalut = newWeapon.CrosshairDefault;
                crosshairTarget = newWeapon.CrosshairTargetInSight;
            }

            //강제로 크로스 헤어 보여주기
            UpdateCrosshairPointAtEnemy(true);
        }
        #endregion
    }
}