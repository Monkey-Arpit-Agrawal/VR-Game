using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    public GameObject targetPrefab;
    public int initialTargets = 10;
    public float radius = 4f;
    public Transform center;

    void Start()
    {
        if (center == null) center = transform;
        for (int i = 0; i < initialTargets; i++)
        {
            Vector3 pos = center.position + Random.onUnitSphere * radius;
            pos.y = Mathf.Clamp(pos.y, 0.5f, 2.0f);
            Instantiate(targetPrefab, pos, Random.rotation);
        }
    }
}
