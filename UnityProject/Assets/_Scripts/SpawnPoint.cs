using UnityEngine;
//made with ai
public class SpawnPoint : MonoBehaviour
{
    public GameObject prefab;
    public bool copyScale = true;   // spawned object gets this marker's size

    GameObject current;

    public bool IsTarget => prefab != null && prefab.GetComponent<Target>() != null;

    public GameObject Spawn()
    {
        Clear();
        if (prefab == null) return null;
        current = Instantiate(prefab, transform.position, transform.rotation);
        if (copyScale) current.transform.localScale = transform.lossyScale;
        return current;
    }

    public void Clear()
    {
        if (current != null) Destroy(current);   // removes leftovers from the last round
        current = null;
    }

    void OnDrawGizmos()
    {
        if (prefab == null) return;
        Gizmos.color = new Color(1f, 0.9f, 0.2f, 0.6f);

        Vector3 scale = copyScale ? transform.lossyScale : prefab.transform.localScale;
        Matrix4x4 root = Matrix4x4.TRS(transform.position, transform.rotation, scale);

        bool drewAny = false;
        foreach (var mf in prefab.GetComponentsInChildren<MeshFilter>())
        {
            if (mf.sharedMesh == null) continue;
            Gizmos.matrix = root * (prefab.transform.worldToLocalMatrix * mf.transform.localToWorldMatrix);
            Gizmos.DrawWireMesh(mf.sharedMesh);
            drewAny = true;
        }
        Gizmos.matrix = Matrix4x4.identity;
        if (!drewAny) Gizmos.DrawWireCube(transform.position, Vector3.one * 0.15f);
    }
}