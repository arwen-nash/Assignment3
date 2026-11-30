using UnityEngine;
//made with ai
public class Target : MonoBehaviour
{
    [Header("Scoring")]
    public int points = 10;
    public float minHitSpeed = 1.5f;

    [Header("Feedback")]
    public AudioClip hitSound;
    [Range(0f, 1f)] public float soundVolume = 1f;
    public GameObject hitParticlePrefab;
    public FloatingText floatingTextPrefab;
    public float textHeightOffset = 0f;

    [Header("Debug")]
    public bool debugLogs = true;
    [HideInInspector] public SpawnPoint spawnPoint;

    Shatterable shatter;
    bool hit;

    string SpawnLabel => spawnPoint != null ? spawnPoint.gameObject.name : gameObject.name;

    void Awake() => shatter = GetComponent<Shatterable>();

    void Start()
    {
        if (debugLogs)
            Debug.Log($"[Target SPAWNED] {SpawnLabel}");
    }

    void OnCollisionEnter(Collision collision)
    {
        if (hit) return;
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;
        if (collision.collider.GetComponentInParent<SuperhotImpact>() == null) return;
        if (collision.relativeVelocity.magnitude < minHitSpeed) return;
        hit = true;

        if (debugLogs)
            Debug.Log($"[Target HIT] {SpawnLabel}");

        ContactPoint c = collision.GetContact(0);

        if (hitSound != null)
            AudioSource.PlayClipAtPoint(hitSound, c.point, soundVolume);
        if (hitParticlePrefab != null)
            Destroy(Instantiate(hitParticlePrefab, c.point, Quaternion.LookRotation(c.normal)), 3f);
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.Add(points);

        FloatingText.Spawn(floatingTextPrefab, transform.position + Vector3.up * textHeightOffset, "+" + points);

        if (shatter != null)
            shatter.Shatter(c.point, c.normal, Vector3.zero);

        GetComponent<Collider>().enabled = false;
        Destroy(gameObject);

        // counted last, so the final target's points and shatter always happen first
        if (GameManager.Instance != null) GameManager.Instance.TargetHit();
    }

    void OnDestroy()
    {
        if (debugLogs)
            Debug.Log($"[Target DESTROYED] {SpawnLabel}");
    }
}