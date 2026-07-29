using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    #region Variables
    [SerializeField] private int initPoolSize;
    [SerializeField] private PooledObject objectToPool;
    private Stack<PooledObject> pool;
    #endregion

    #region Properties
    public int InitPoolSize => initPoolSize;
    #endregion

    #region Unity Event Methods
    private void Awake()
    {
        if (objectToPool == null) return;
        pool = new Stack<PooledObject>();
    }

    private void Start()
    {
        PooledObject instance = null;

        for (int i = 0; i < initPoolSize; i++)
        {
            instance = Instantiate(objectToPool);
            instance.Pool = this;
            instance.gameObject.SetActive(false);

            pool.Push(instance);
        }
    }
    #endregion

    #region Custom Methods
    public PooledObject GetPooledObject()
    {
        if (objectToPool == null) return null;
        if (pool.Count <= 0)
        {
            PooledObject newInstance = Instantiate(objectToPool);
            newInstance.Pool = this;
            return newInstance;
        }
        PooledObject nextInstance = pool.Pop();
        nextInstance.gameObject.SetActive(true);
        return nextInstance;
    }

    public void ReturnToPool(PooledObject pooledObject)
    {
        pooledObject.gameObject.SetActive(false);
        pool.Push(pooledObject);
    }
    #endregion
}
