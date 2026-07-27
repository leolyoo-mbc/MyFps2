using System.Collections.Generic;
using Unity.FPS.Game;
using UnityEngine;
using UnityEngine.Events;

namespace Unity.FPS.Gameplay
{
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

        private UnityAction<WeaponController> OnSwitchToWeapon;

        [SerializeField, Tooltip("무기 교체 상태")]
        private WeaponSwitchState weaponSwitchState = WeaponSwitchState.Down;

        [SerializeField, Tooltip("무기의 최종 위치 연산 결과")]
        private Vector3 weaponMainLocalPosition = Vector3.zero;

        [SerializeField, Tooltip("기본 무기 위치")]
        private Transform defaultWeaponPosition;

        [SerializeField, Tooltip("내린 무기 위치")]
        private Transform downWeaponPosition;

        [SerializeField]
        private int weaponSwitchNewWeaponIndex = -1;

        [SerializeField]
        private float weaponSwitchTimeStarted = 0f;

        [SerializeField]
        private float weaponSwitchDelay = 1f;

        [SerializeField]
        private List<WeaponController> startingWeapons = new();

        [SerializeField]
        private Transform weaponParentSocket;

        [SerializeField]
        private WeaponController[] weaponSlots = new WeaponController[9];

        [SerializeField]
        private int activeWeaponIndex = 0;
        #endregion

        #region Properties
        public int ActiveWeaponIndex => activeWeaponIndex;
        #endregion

        #region Unity Event Method
        private void Awake()
        {
            playerInputHandler = GetComponent<PlayerInputHandler>();
        }

        private void Start()
        {
            activeWeaponIndex = 0;

            foreach (var weapon in startingWeapons)
            {
                AddWeapon(weapon);
            }
        }

        private void Update()
        {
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
        }

        private void LateUpdate()
        {
            UpdateWeaponSwitchng();
        }
        #endregion

        #region Custom Method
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
                        newWeapon.ShowWeapon(true);
                    }
                    else
                    {
                        weaponSwitchState = WeaponSwitchState.Down;
                    }
                }
                else if (weaponSwitchState == WeaponSwitchState.PutUpNew)
                {
                    WeaponController activeWeapon = GetActiveWeapon();
                    if (activeWeapon != null)
                    {
                        activeWeapon.ShowWeapon(true);
                    }

                    switchingTimeFactor = 0f;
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
        #endregion
    }
}
