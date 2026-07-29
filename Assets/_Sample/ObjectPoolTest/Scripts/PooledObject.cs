using UnityEngine;

public class PooledObject : MonoBehaviour
{
    #region Variables
    [SerializeField] private ObjectPool pool;
    #endregion

    #region Properties
    public ObjectPool Pool { get => pool; set => pool = value; }
    #endregion

    #region Custom Methods
    public void Release()
    {
        pool.ReturnToPool(this);
    }
    #endregion
}
