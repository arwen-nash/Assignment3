using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
//made with ai
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    // Other scripts (spawner, game over loader) listen to these
    public static event Action<int> RoundStarted;   // the round number that just began
    public static event Action<int> RoundWon;       // the round number just cleared
    public static event Action GameOver;

    [Header("Timer")]
    public float startingTime = 180f;
    [Range(0.3f, 1f)] public float timeMultiplierPerRound = 0.85f;
    public float minimumTime = 45f;
    public float startDelay = 3f;
    public float nextRoundDelay = 3f;

    [Header("HUD text (all optional)")]
    public TMP_Text timerLabel;
    public TMP_Text roundLabel;
    public TMP_Text targetsLabel;
    public TMP_Text messageLabel;
    public float messageSeconds = 2f;
    public Color normalColour = Color.white;
    public Color warningColour = Color.red;
    public float warningBelowSeconds = 30f;

    [Header("Debug")]
    public bool logTargetChanges = true;

    public bool IsPlaying { get; private set; }
    public int Round { get; private set; }
    public float TimeRemaining { get; private set; }

    int targetCount = -1;
    bool roundHadTargets;
    float checkTimer;
    float nextRoundTime;
    float messageTimer;

    // Kept so the other scripts still compile. The count comes from the scene itself.
    public void RegisterTarget(Target t) { }
    public void UnregisterTarget(Target t) { }
    public void TargetHit() { }
    public void SetRoundTargets(List<Target> targets) { }

    void Awake() => Instance = this;

    void Start()
    {
        nextRoundTime = startingTime;
        TimeRemaining = startingTime;
        ShowMessage("GET READY");
        Invoke(nameof(StartRound), startDelay);
    }

    void StartRound()
    {
        Round++;
        TimeRemaining = nextRoundTime;
        IsPlaying = true;
        roundHadTargets = false;
        ShowMessage(Round == 1 ? "GO!" : "ROUND " + Round);
        RoundStarted?.Invoke(Round);
    }

    void RefreshTargetCount()
    {
        var found = FindObjectsByType<Target>(FindObjectsSortMode.None);
        int count = found.Length;
        if (count > 0) roundHadTargets = true;

        if (count != targetCount && logTargetChanges)
        {
            Debug.Log($"[Targets] {count} left");
            if (count > 0 && count <= 3)
                foreach (var t in found) Debug.Log($"[Targets]   {t.name} at {t.transform.position}", t);
        }
        targetCount = count;

        if (IsPlaying && roundHadTargets && count == 0) WinRound();
    }

    void WinRound()
    {
        Debug.Log("[Round] cleared");
        IsPlaying = false;
        nextRoundTime = Mathf.Max(minimumTime, nextRoundTime * timeMultiplierPerRound);
        ShowMessage("ROUND CLEAR!");
        RoundWon?.Invoke(Round);
        Invoke(nameof(StartRound), nextRoundDelay);
    }

    void EndGame()
    {
        IsPlaying = false;
        CancelInvoke(nameof(StartRound));
        GameOver?.Invoke();
    }

    void Update()
    {
        checkTimer -= Time.deltaTime;
        if (checkTimer <= 0f)
        {
            checkTimer = 0.2f;
            RefreshTargetCount();
        }

        if (IsPlaying)
        {
            TimeRemaining -= Time.deltaTime;
            if (TimeRemaining <= 0f) { TimeRemaining = 0f; EndGame(); }
        }

        if (messageTimer > 0f)
        {
            messageTimer -= Time.deltaTime;
            if (messageTimer <= 0f && messageLabel != null) messageLabel.text = "";
        }

        UpdateHud();
    }

    [ContextMenu("DEBUG: Force round clear")]
    void DebugForceWin()
    {
        if (IsPlaying) WinRound();
    }

    void ShowMessage(string text, bool persist = false)
    {
        if (messageLabel == null) return;
        messageLabel.text = text;
        messageTimer = persist ? 0f : messageSeconds;
    }

    void UpdateHud()
    {
        if (timerLabel != null)
        {
            int total = Mathf.CeilToInt(TimeRemaining);
            timerLabel.text = $"{total / 60}:{total % 60:00}";
            timerLabel.color = TimeRemaining <= warningBelowSeconds ? warningColour : normalColour;
        }
        if (roundLabel != null) roundLabel.text = "ROUND " + Mathf.Max(1, Round);
        if (targetsLabel != null) targetsLabel.text = "TARGETS: " + Mathf.Max(0, targetCount);
    }
}