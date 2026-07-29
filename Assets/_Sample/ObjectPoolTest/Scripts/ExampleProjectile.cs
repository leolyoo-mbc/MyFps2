using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PooledObject))]
public class ExampleProjectile : MonoBehaviour
{
    #region Variables
    [SerializeField, Tooltip("비활성화 딜레이")] private float timeoutDelay = 3f;
    private PooledObject pooledObject;
    #endregion

    #region Unity Event Methods
    private void Awake()
    {
        pooledObject = GetComponent<PooledObject>();
    }
    #endregion

    #region Custom Methods
    public void Deactivate()
    {
        StartCoroutine(DeactivateRoutine(timeoutDelay));
    }

    private IEnumerator DeactivateRoutine(float delay)
    {
        yield return new WaitForSeconds(delay);

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.rotation = Quaternion.identity;
        }

        pooledObject.Release();
    }
    #endregion
}
