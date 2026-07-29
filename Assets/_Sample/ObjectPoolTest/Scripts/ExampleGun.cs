using UnityEngine;

public class ExampleGun : MonoBehaviour
{
    #region Variables
    [SerializeField] private InputSystem_Actions input;

    [SerializeField] private ObjectPool pool;

    [SerializeField] private float muzzleVelocity = 700f;
    [SerializeField] private Transform muzzlePosition;
    [SerializeField] private float cooldownWindow = 0.1f;

    [SerializeField] private float nextTimeToShoot = 0f;
    #endregion

    #region Unity Event Methods
    private void Awake()
    {
        input = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        input.Enable();
    }

    private void OnDisable()
    {
        input.Disable();
    }

    private void FixedUpdate()
    {
        if (pool == null) return;
        if (input.Player.Attack.IsPressed() && Time.time >= nextTimeToShoot)
        {
            PooledObject bullet = pool.GetPooledObject();
            if (bullet != null)
            {
                GameObject bulletGO = bullet.gameObject;
                bulletGO.SetActive(true);

                bulletGO.transform.SetPositionAndRotation(muzzlePosition.position, muzzlePosition.rotation);
                bulletGO.GetComponent<Rigidbody>().AddForce(bulletGO.transform.forward * muzzleVelocity, ForceMode.Acceleration);

                ExampleProjectile projectile = bulletGO.GetComponent<ExampleProjectile>();
                projectile.Deactivate();

                nextTimeToShoot = Time.time + cooldownWindow;
            }
        }
    }
    #endregion

    #region Custom Event
    #endregion
}
