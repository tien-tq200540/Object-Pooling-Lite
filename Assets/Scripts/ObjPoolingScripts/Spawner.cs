using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private Pooler pooler;
    [SerializeField] private Transform holder; //for cleaning hierarchy

    private void Awake()
    {
        pooler = GetComponentInChildren<Pooler>();
    }

    public virtual Transform Spawn(Transform prefab, bool isActive = true)
    {
        //Get object from pool
        Transform newObj = pooler.GetObjFromPool(prefab);

        //If not, create new object
        if (newObj == null) newObj = Instantiate(prefab);

        //Set datas/stats if needed
        newObj.name = prefab.name;
        newObj.gameObject.SetActive(isActive);
        newObj.SetParent(holder);
        Despawn newObjDespawn = newObj.GetComponentInChildren<Despawn>();
        if (newObjDespawn != null) newObjDespawn.SetPooler(pooler);

        //return new object
        return newObj;
    }
}
