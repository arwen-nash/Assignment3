using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
//made with ai
[RequireComponent(typeof(Shatterable))]
[RequireComponent(typeof(XRGrabInteractable))]
public class StartTriangleTrigger : MonoBehaviour
{
    [Header("Scene")]
    public string gameplaySceneName = "Gameplay"; // Match your exact scene name in Build Profiles
    public float loadDelay = 0.8f;

    [Header("Optional Audio")]
    public AudioClip grabSound;
    [Range(0f, 1f)] public float volume = 1f;

    XRGrabInteractable grabInteractable;
    Shatterable shatterable;
    bool triggered;

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        shatterable = GetComponent<Shatterable>();
    }

    void OnEnable()
    {
        grabInteractable.selectEntered.AddListener(OnGrabbed);
    }

    void OnDisable()
    {
        grabInteractable.selectEntered.RemoveListener(OnGrabbed);
    }

    void OnGrabbed(SelectEnterEventArgs args)
    {
        if (triggered) return;
        triggered = true;

        // Prevent grabbing again while shattering/loading
        grabInteractable.enabled = false;

        Vector3 hitPoint = args.interactorObject != null
            ? args.interactorObject.transform.position
            : transform.position;

        Vector3 normal = (args.interactorObject != null)
            ? (transform.position - args.interactorObject.transform.position).normalized
            : Vector3.up;

        if (normal.sqrMagnitude < 0.001f) normal = Vector3.up;

        Vector3 interactorVel = Vector3.zero;
        if (args.interactorObject is Component interactorComp)
        {
            var rb = interactorComp.GetComponentInParent<Rigidbody>();
            if (rb != null) interactorVel = rb.linearVelocity;
        }

        if (grabSound != null)
            AudioSource.PlayClipAtPoint(grabSound, hitPoint, volume);

        shatterable.Shatter(hitPoint, normal, interactorVel);

        // Hide the original triangle so only the shattered pieces remain
        foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = false;
        foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;

        StartCoroutine(LoadGameplayAfterDelay());
    }

    IEnumerator LoadGameplayAfterDelay()
    {
        yield return new WaitForSeconds(loadDelay);
        SceneManager.LoadScene(gameplaySceneName);
    }
}