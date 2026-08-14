using System.Collections.Generic;
using UnityEngine;

public class Pooler : MonoBehaviour
{
    [SerializeField] private List<Transform> poolObj = new();

    public virtual void ReturnObjToPool(Transform obj)
    {
        //Check conditions if needed

        //Return back to pool
        poolObj.Add(obj);
        obj.gameObject.SetActive(false);
    }

    public virtual Transform GetObjFromPool(Transform prefab)
    {
        Transform obj = null;

        //Check condition to match with prefab. Example:
        foreach (Transform t in poolObj)
        {
            if (prefab.name.Equals(t.name))
            {
                obj = t;
                poolObj.Remove(t);
                break;
            }
        }

        //Get object from pool, or return null if can't find object that needed
        return obj;
    }
}
