using System.Collections.Generic;
using UnityEngine;
//made with ai
public class RoundSpawner : MonoBehaviour
{
    [Header("Random target sets")]
    public bool randomTargetSet = true;
    public int minTargets = 4;
    public int maxTargets = 6;

    [Header("Shrinking targets")]
    public bool shrinkTargets = true;
    public int shrinkStartsAtRound = 3;
    [Range(0.5f, 1f)] public float shrinkPerRound = 0.85f;    // each round multiplies the size by this
    [Range(0.2f, 1f)] public float minSizeFactor = 0.5f;      // the cut-off: never smaller than this
    public float pointsMultiplierAtMinSize = 3f;              // points at the cut-off size

    SpawnPoint[] points;

    void Awake() => points = FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None);

    void OnEnable() => GameManager.RoundStarted += OnRoundStarted;
    void OnDisable() => GameManager.RoundStarted -= OnRoundStarted;

    void Start() => SpawnAll(1);   // everything is in place during GET READY

    void OnRoundStarted(int round)
    {
        if (round > 1) SpawnAll(round);
    }

    void SpawnAll(int round)
    {
        float factor = SizeFactor(round);

        var targetPoints = new List<SpawnPoint>();
        foreach (var p in points)
        {
            if (p.IsTarget) targetPoints.Add(p);
            else p.Spawn();   // throwables always come back
        }

        // shuffle the target markers, then use the first few
        for (int i = targetPoints.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (targetPoints[i], targetPoints[j]) = (targetPoints[j], targetPoints[i]);
        }

        int count = targetPoints.Count;
        if (randomTargetSet)
            count = Mathf.Min(targetPoints.Count, Random.Range(minTargets, maxTargets + 1));

        var spawned = new List<Target>();
        for (int i = 0; i < targetPoints.Count; i++)
        {
            if (i >= count) { targetPoints[i].Clear(); continue; }

            GameObject go = targetPoints[i].Spawn();
            if (go == null) continue;

            ApplyDifficulty(go, targetPoints[i].prefab, factor);
            var t = go.GetComponent<Target>();
            if (t != null)
            {
                t.spawnPoint = targetPoints[i];
                spawned.Add(t);
            }
        }

        if (GameManager.Instance != null) GameManager.Instance.SetRoundTargets(spawned);

        Debug.Log($"Round {round}: {spawned.Count} of {targetPoints.Count} targets, size x{factor:F2}");
    }

    float SizeFactor(int round)
    {
        if (!shrinkTargets || round < shrinkStartsAtRound) return 1f;
        int steps = round - shrinkStartsAtRound + 1;
        return Mathf.Max(minSizeFactor, Mathf.Pow(shrinkPerRound, steps));
    }

    void ApplyDifficulty(GameObject go, GameObject prefab, float factor)
    {
        if (factor >= 0.999f) return;

        // width and height shrink, thickness stays so fast throws can't pass through
        Vector3 s = go.transform.localScale;
        go.transform.localScale = new Vector3(s.x * factor, s.y * factor, s.z);

        var t = go.GetComponent<Target>();
        var baseTarget = prefab.GetComponent<Target>();
        if (t == null || baseTarget == null) return;

        float progress = Mathf.InverseLerp(1f, minSizeFactor, factor);   // 0 at full size, 1 at the cut-off
        float mult = Mathf.Lerp(1f, pointsMultiplierAtMinSize, progress);
        t.points = Mathf.Max(baseTarget.points, Mathf.RoundToInt(baseTarget.points * mult / 5f) * 5);
    }
}