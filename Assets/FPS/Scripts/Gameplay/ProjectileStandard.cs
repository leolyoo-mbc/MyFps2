using System.Collections.Generic;
using Unity.FPS.Game;
using UnityEngine;

namespace Unity.FPS.Gameplay
{
    public class ProjectileStandard : ProjectileBase
    {
        #region Variables
        [SerializeField] private float maxLifeTime = 5f;
        private float speed = 20f;
        [SerializeField, Tooltip("발사체 오브젝트 기준점")]
        private Transform root;
        [SerializeField, Tooltip("발사체 맨 앞 기준점")]
        private Transform tip;


        [SerializeField] private Vector3 lastRootPosition;
        [SerializeField] private Vector3 velocity;

        [SerializeField, Tooltip("중력 계수값")]
        private float gravityDown = 0f;

        [SerializeField, Tooltip("충돌 체크 범위(구의 반경")]
        float radius = 0.01f;
        [SerializeField, Tooltip("충돌 레이어 마스크")]
        LayerMask hitTableLayers = -1;

        private List<Collider> ignoredColliders; // 충돌 체크에서 제외되는 충돌체 리스트
        [SerializeField, Tooltip("충돌 이펙트 프리팹")]
        private GameObject impactVFXPrefab;
        [SerializeField]
        private float impactVFXLifeTime = 3f;
        [SerializeField, Tooltip("충돌 이펙트 생성 위치 조정")]
        private float impactVFXSpawnOffset = 0.1f;

        [SerializeField, Tooltip("충돌 사운드")]
        private AudioClip impactSFXClip;
        #endregion

        #region Unity Event Methods
        private void OnEnable()
        {
            onShoot += OnShoot;
        }

        private void OnDisable()
        {
            onShoot -= OnShoot;
        }
        #endregion

        #region Custom Methods
        private void OnShoot()
        {
            Destroy(gameObject, maxLifeTime);

            velocity = transform.forward * speed;
            transform.position += InheritedMuzzleVelocity * Time.deltaTime;
            lastRootPosition = root.position;

            // TODO: 충돌 무시 리스트에 등록: 쏘는 플레어이의 충돌체
        }
        #endregion
    }
}