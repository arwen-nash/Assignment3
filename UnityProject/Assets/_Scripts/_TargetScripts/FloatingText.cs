using UnityEngine;
using TMPro;
//made with ai
public class FloatingText : MonoBehaviour
{
    public float lifetime = 1f;
    public float riseSpeed = 0.3f;

    TMP_Text label;
    Color startColour;
    float t;

    public static FloatingText Spawn(FloatingText prefab, Vector3 position, string text)
    {
        if (prefab == null) return null;
        var ft = Instantiate(prefab, position, Quaternion.identity);
        ft.Setup(text);
        return ft;
    }

    void Awake()
    {
        Destroy(gameObject, lifetime + 0.2f);   // safety: always cleans itself up

        label = GetComponentInChildren<TMP_Text>();
        if (label == null)
        {
            Debug.LogError("FloatingText: no TextMeshPro component found on " + name, this);
            return;
        }
        startColour = label.color;
    }

    public void Setup(string text)
    {
        if (label != null) label.text = text;
    }

    void Update()
    {
        if (label == null) return;

        t += Time.deltaTime;
        transform.position += Vector3.up * riseSpeed * Time.deltaTime;

        if (Camera.main != null)   // face the player
            transform.rotation = Quaternion.LookRotation(transform.position - Camera.main.transform.position);

        float alpha = 1f - Mathf.Clamp01((t / lifetime - 0.5f) * 2f);   // fades in the second half
        label.color = new Color(startColour.r, startColour.g, startColour.b, alpha);
    }
}