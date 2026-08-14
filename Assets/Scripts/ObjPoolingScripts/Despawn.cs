using UnityEngine;

public class Despawn : MonoBehaviour
{
    [SerializeField] private Pooler pooler;
    [SerializeField] private float despawnTime = 2f;

    private void OnEnable()
    {
        Invoke(nameof(DespawnObj), despawnTime);
    }

    protected virtual void DespawnObj()
    {
        pooler.ReturnObjToPool(transform.parent);
    }

    public void SetPooler(Pooler pooler)
    {
        this.pooler = pooler;
    }
}
