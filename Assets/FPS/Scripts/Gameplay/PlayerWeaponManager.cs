using System.Collections.Generic;
using Unity.FPS.Game;
using UnityEngine;
using UnityEngine.Events;

namespace Unity.FPS.Gameplay
{
    [RequireComponent(typeof(PlayerInputHandler))]
    [RequireComponent(typeof(PlayerCharacterController))]
    public class PlayerWeaponManager : MonoBehaviour
    {
        public enum WeaponSwitchState
        {
            Up, // 무기 들고 있는 상태
            Down, // 무기 내린 상태
            PutDownPrevious, // 무기를 교체하기 위해 내리려는 상태
            PutUpNew, // 다운 상태에서 무기 교체 후 올리려는 상태
        }

        #region Variables
        [SerializeField]
        private PlayerInputHandler playerInputHandler;

        public UnityAction<WeaponController> OnSwitchToWeapon;

        [SerializeField]
        private List<WeaponController> startingWeapons = new();

        [SerializeField]
        private Transform weaponParentSocket;

        [SerializeField]
        private WeaponController[] weaponSlots = new WeaponController[9];

        [SerializeField]
        private int activeWeaponIndex = 0;

        [Header("무기 교체 관련")]
        [SerializeField, Tooltip("무기 교체 상태")]
        private WeaponSwitchState weaponSwitchState = WeaponSwitchState.Down;

        [SerializeField, Tooltip("무기의 최종 위치 연산 결과")]
        private Vector3 weaponMainLocalPosition = Vector3.zero;

        [SerializeField, Tooltip("기본 무기 위치")]
        private Transform defaultWeaponPosition;

        [SerializeField, Tooltip("내린 무기 위치")]
        private Transform downWeaponPosition;

        [SerializeField, Tooltip("무기 조준 위치")]
        private Transform aimingWeaponPosition;

        [Header("교체 연출에 필요한 설정값")]
        [SerializeField]
        private int weaponSwitchNewWeaponIndex = -1;
        [SerializeField]
        private float weaponSwitchTimeStarted = 0f;
        [SerializeField]
        private float weaponSwitchDelay = 1f;

        [Header("적 타겟팅")]
        [SerializeField, Tooltip("적 타겟팅 여부")]
        private bool isPointingAtEnemy = false;
        [SerializeField, Tooltip("무기 전용 카메라")]
        private Camera weaponCamera;

        [Header("카메라")]
        [SerializeField]
        private PlayerCharacterController playerCharacterController;
        [SerializeField, Tooltip("FOV 기본값")]
        private float defaultFov = 60f;
        [SerializeField, Tooltip("무기 FOV 계수값")]
        private float weaponFovMultiplier = 1f;

        [Header("조준")]
        [SerializeField, Tooltip("조준 여부")]
        private bool isAiming = false;
        [SerializeField, Tooltip("조준 연출 속도")]
        private float aimingAnimationSpeed = 10f;

        [Header("무기 흔들림")]
        [SerializeField, Tooltip("Sin 곡선의 속도 계수")]
        private float bobFrequency = 10f;
        [SerializeField, Tooltip("무기 흔들림의 Lerp 계수")]
        private float bobSharpness = 10f;
        [SerializeField, Tooltip("기본 흔들림")]
        private float defaultBobAmount = 0.05f;
        [SerializeField, Tooltip("조준 시 흔들림")]
        private float aimingBobAmount = 0.02f;

        [SerializeField, Tooltip("이동 속도에 따른 흔들림 계수")]
        private float m_WeaponBobFactor;
        [SerializeField, Tooltip("바로 이전 프레임에서의 캐릭터 위치")]
        private Vector3 m_LastCharactorPosition;
        [SerializeField, Tooltip("최종적으로 계산된 흔들림")]
        private Vector3 m_WeaponBobLocalPosition;

        [Header("무기 반동")]
        [SerializeField, Tooltip("무기가 뒤로 밀리는 속도 Lerp 계수")]
        private float recoilSharpness = 50f;
        [SerializeField, Tooltip("무기가 뒤로 밀리는 최대 거리")]
        private float maxRecoilDistance = 0.5f;
        [SerializeField, Tooltip("무기가 제자리로 돌아오는 속도 Lerp 계수")]
        private float recoilRepositionSharpness = 10f;
        [SerializeField]
        private Vector3 accumulateRecoil = Vector3.zero;
        [SerializeField, Tooltip("반동 연산 결과값")]
        private Vector3 weaponRecoilLocalPosition = Vector3.zero;
        #endregion

        #region Properties
        public int ActiveWeaponIndex => activeWeaponIndex;
        public bool IsPointingAtEnemy => isPointingAtEnemy;
        public bool IsAiming => isAiming;
        #endregion

        #region Unity Event Method
        private void Awake()
        {
            playerInputHandler = GetComponent<PlayerInputHandler>();
            playerCharacterController = GetComponent<PlayerCharacterController>();
        }

        private void Start()
        {
            activeWeaponIndex = 0;

            foreach (var weapon in startingWeapons)
            {
                AddWeapon(weapon);
            }
        }

        private void OnEnable()
        {
            OnSwitchToWeapon += OnWeaponSwitched;
        }

        private void OnDisable()
        {
            OnSwitchToWeapon -= OnWeaponSwitched;
        }

        private void Update()
        {
            WeaponController activeWeapon = GetActiveWeapon();

            if (weaponSwitchState == WeaponSwitchState.Up)
            {
                isAiming = playerInputHandler.GetAimInputHeld();

                bool successFire = activeWeapon.HandleShootInputs(playerInputHandler.GetFireInputDown(), playerInputHandler.GetFireInputHeld(), playerInputHandler.GetFireInputReleased());

                if (successFire)
                {
                    accumulateRecoil += Vector3.back * activeWeapon.RecoilForce;
                    accumulateRecoil = Vector3.ClampMagnitude(accumulateRecoil, maxRecoilDistance);
                }
            }

            isAiming = playerInputHandler.GetAimInputHeld();

            if (
                weaponSwitchState == WeaponSwitchState.Up
                || weaponSwitchState == WeaponSwitchState.Down
            )
            {
                if (playerInputHandler.GetSwitchWeaponNextInput())
                {
                    SwitchWeapon(true);
                }
                else if (playerInputHandler.GetSwitchWeaponPreviousInput())
                {
                    SwitchWeapon(false);
                }
            }

            isPointingAtEnemy = false;

            if (activeWeapon)
            {
                if (Physics.Raycast(weaponCamera.transform.position,
                    weaponCamera.transform.forward, out RaycastHit hit, 100f))
                {
                    //Debug.Log($"hit {hit.collider.gameObject.name}");
                    Health enemyHealth = hit.collider.GetComponentInParent<Health>();
                    if (enemyHealth)
                    {
                        isPointingAtEnemy = true;
                    }
                }
            }
        }

        private void LateUpdate()
        {
            UpdateWeaponRecoil();
            UpdateWeaponAiming();
            UpdateWeaponBob();
            UpdateWeaponSwitchng();

            weaponParentSocket.localPosition = weaponMainLocalPosition + m_WeaponBobLocalPosition + weaponRecoilLocalPosition;
        }
        #endregion

        #region Custom Method
        private void UpdateWeaponRecoil()
        {
            if (weaponRecoilLocalPosition.z >= accumulateRecoil.z * 0.99f)
            {
                weaponRecoilLocalPosition = Vector3.Lerp(
                    weaponRecoilLocalPosition, accumulateRecoil, recoilSharpness * Time.deltaTime
                    );

            }
            else
            {
                weaponRecoilLocalPosition = Vector3.Lerp(
                    weaponRecoilLocalPosition, Vector3.zero, recoilRepositionSharpness * Time.deltaTime
                        );

                accumulateRecoil = weaponRecoilLocalPosition;
            }
        }

        private void UpdateWeaponBob()
        {
            if (Time.deltaTime == 0) return;

            Vector3 velocity = (playerCharacterController.transform.position - m_LastCharactorPosition) / Time.deltaTime;

            float movementFactor = 0f;
            if (playerCharacterController.IsGrounded)
            {
                movementFactor = Mathf.Clamp01(velocity.magnitude / (playerCharacterController.MaxSpeedOnGround * playerCharacterController.SprintSpeedModifier));
            }

            m_WeaponBobFactor = Mathf.Lerp(m_WeaponBobFactor, movementFactor, bobSharpness * Time.deltaTime);

            float bobAmount = isAiming ? aimingBobAmount : defaultBobAmount;
            float frequency = bobFrequency;

            float hBobValue = Mathf.Sin(Time.time * frequency) * bobAmount * m_WeaponBobFactor;
            float vBobValue = ((Mathf.Sin(Time.time * frequency * 2) * 0.5f) + 0.5f) * bobAmount * m_WeaponBobFactor;

            m_WeaponBobLocalPosition.x = hBobValue;
            m_WeaponBobLocalPosition.y = Mathf.Abs(vBobValue);
            m_LastCharactorPosition = playerCharacterController.transform.position;
        }

        private void SetFov(float fov)
        {
            playerCharacterController.PlayerCamera.fieldOfView = fov;
            weaponCamera.fieldOfView = fov * weaponFovMultiplier;
        }

        private void UpdateWeaponAiming()
        {
            //상태 체크
            if (weaponSwitchState != WeaponSwitchState.Up)
                return;

            WeaponController activeWeapon = GetActiveWeapon();
            if (IsAiming && activeWeapon)
            {
                weaponMainLocalPosition = Vector3.Lerp(weaponMainLocalPosition,
                   aimingWeaponPosition.localPosition + activeWeapon.AimOffset,
                   aimingAnimationSpeed * Time.deltaTime);
                SetFov(Mathf.Lerp(playerCharacterController.PlayerCamera.fieldOfView,
                    activeWeapon.AimZoomRatio * defaultFov, aimingAnimationSpeed * Time.deltaTime));
            }
            else
            {
                weaponMainLocalPosition = Vector3.Lerp(weaponMainLocalPosition,
                   defaultWeaponPosition.localPosition, aimingAnimationSpeed * Time.deltaTime);
                SetFov(Mathf.Lerp(playerCharacterController.PlayerCamera.fieldOfView,
                    defaultFov, aimingAnimationSpeed * Time.deltaTime));
            }
        }

        // 무기 상태 변화로 무기 교체 연출
        private void UpdateWeaponSwitchng()
        {
            // Lerp 계수
            float switchingTimeFactor = 0f;

            if (weaponSwitchDelay == 0f)
            {
                switchingTimeFactor = 1f;
            }
            else
            {
                switchingTimeFactor = Mathf.Clamp01(
                    (Time.time - weaponSwitchTimeStarted) / weaponSwitchDelay
                );
            }

            if (switchingTimeFactor >= 1)
            {
                if (weaponSwitchState == WeaponSwitchState.PutDownPrevious)
                {
                    WeaponController oldWeapon = GetActiveWeapon();
                    if (oldWeapon != null)
                    {
                        oldWeapon.ShowWeapon(false);
                    }

                    activeWeaponIndex = weaponSwitchNewWeaponIndex;
                    WeaponController newWeapon = GetWeaponAtSlotIndex(weaponSwitchNewWeaponIndex);
                    OnSwitchToWeapon?.Invoke(newWeapon);

                    switchingTimeFactor = 0f;
                    if (newWeapon != null)
                    {
                        weaponSwitchTimeStarted = Time.time;
                        weaponSwitchState = WeaponSwitchState.PutUpNew;
                    }
                    else
                    {
                        weaponSwitchState = WeaponSwitchState.Down;
                    }
                }
                else if (weaponSwitchState == WeaponSwitchState.PutUpNew)
                {
                    weaponSwitchState = WeaponSwitchState.Up;
                }
            }

            // 무기 스위치 이동 연출
            if (weaponSwitchState == WeaponSwitchState.PutDownPrevious)
            {
                weaponMainLocalPosition = Vector3.Lerp(
                    defaultWeaponPosition.localPosition,
                    downWeaponPosition.localPosition,
                    switchingTimeFactor
                );
            }
            else if (weaponSwitchState == WeaponSwitchState.PutUpNew)
            {
                weaponMainLocalPosition = Vector3.Lerp(
                    downWeaponPosition.localPosition,
                    defaultWeaponPosition.localPosition,
                    switchingTimeFactor
                );
            }

            if (weaponParentSocket != null)
            {
                weaponParentSocket.localPosition = weaponMainLocalPosition;
            }
        }

        public bool AddWeapon(WeaponController weaponPrefab)
        {
            if (weaponPrefab == null)
                return false;

            if (HasWeapon(weaponPrefab) != null)
            {
                Debug.LogWarning($"이미 {weaponPrefab.name} 무기를 가지고 있습니다.");
                return false;
            }

            for (int i = 0; i < weaponSlots.Length; i++)
            {
                if (weaponSlots[i] == null)
                {
                    WeaponController weaponInstance = Instantiate(weaponPrefab, weaponParentSocket);
                    weaponInstance.transform.localPosition = Vector3.zero;
                    weaponInstance.transform.localRotation = Quaternion.identity;

                    weaponInstance.Owner = gameObject;
                    weaponInstance.SourcePrefab = weaponPrefab.gameObject;
                    weaponInstance.ShowWeapon(false);

                    weaponSlots[i] = weaponInstance;
                    return true;
                }
            }

            return false;
        }

        public WeaponController HasWeapon(WeaponController weaponPrefab)
        {
            for (int i = 0; i < weaponSlots.Length; i++)
            {
                if (
                    weaponSlots[i] != null
                    && weaponSlots[i].SourcePrefab == weaponPrefab.gameObject
                )
                {
                    return weaponSlots[i];
                }
            }

            return null;
        }

        public WeaponController GetWeaponAtSlotIndex(int index)
        {
            if (index < 0 || index >= weaponSlots.Length)
                return null;

            return weaponSlots[index];
        }

        public WeaponController GetActiveWeapon()
        {
            return GetWeaponAtSlotIndex(activeWeaponIndex);
        }

        // 무기 교체하기, ascendingOrder: 오름차순, 내림차순으로 무기 교체하기
        public void SwitchWeapon(bool ascendingOrder)
        {
            int newWeaponIndex = -1;
            int closestSlotDistance = weaponSlots.Length;
            for (int i = 0; i < weaponSlots.Length; i++)
            {
                if (i != activeWeaponIndex && GetWeaponAtSlotIndex(i) != null)
                {
                    int distanceToActiveIndex = GetDistanceBetweenWeaponSlots(
                        activeWeaponIndex,
                        i,
                        ascendingOrder
                    );
                    if (distanceToActiveIndex < closestSlotDistance)
                    {
                        closestSlotDistance = distanceToActiveIndex;
                        newWeaponIndex = i;
                    }
                }
            }

            // 새로운 무기의 인덱스로 무기 교체
            SwitchWeaponIndex(newWeaponIndex);
        }

        private void SwitchWeaponIndex(int newWeaponIndex)
        {
            if (
                newWeaponIndex < 0
                || newWeaponIndex >= weaponSlots.Length
                || newWeaponIndex == activeWeaponIndex
            )
                return;

            weaponSwitchNewWeaponIndex = newWeaponIndex;
            weaponSwitchTimeStarted = Time.time;

            if (GetActiveWeapon() == null)
            {
                weaponMainLocalPosition = downWeaponPosition.localPosition;
                weaponSwitchState = WeaponSwitchState.PutUpNew;
                activeWeaponIndex = weaponSwitchNewWeaponIndex;

                WeaponController newWeapon = GetWeaponAtSlotIndex(weaponSwitchNewWeaponIndex);
                OnSwitchToWeapon?.Invoke(newWeapon);

                if (newWeapon != null)
                {
                    newWeapon.ShowWeapon(true);
                }
            }
            else
            {
                weaponSwitchState = WeaponSwitchState.PutDownPrevious;
            }
        }

        private int GetDistanceBetweenWeaponSlots(int fromIndex, int toIndex, bool ascendingOrder)
        {
            int distance = 0;

            distance = ascendingOrder ? toIndex - fromIndex : fromIndex - toIndex;

            if (distance < 0)
            {
                distance = distance + weaponSlots.Length;
            }
            return distance;
        }

        private void OnWeaponSwitched(WeaponController newWeapon)
        {
            if (newWeapon != null)
            {
                newWeapon.ShowWeapon(true);
            }
        }
        #endregion
    }
}
