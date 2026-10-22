using UnityEngine;

public class NightTimelineUI : MonoBehaviour
{
    [SerializeField] private TimeManager timeManager;

    [Header("UI")]
    [SerializeField] private GameObject timelineRoot;
    [SerializeField] private RectTransform marker;

    [Header("動き")]
    [Tooltip("大きいほどマーカーが早く追従する。0なら補間無しで分刻みにカクッと動く")]
    [SerializeField] private float smoothSpeed = 8f;

    private float displyaedProgress;

    private void OnEnable()
    {
        if (timeManager == null) return;
        timeManager.OnDayStarted += HandleDayStaretd;
        timeManager.OnNightStarted += HandleNightStarted;
    }

    private void OnDisable()
    {
        if (timeManager == null) return;
        timeManager.OnDayStarted -= HandleDayStaretd;
        timeManager.OnNightStarted -= HandleNightStarted;
    }

    private void HandleDayStaretd(int day)
    {
        timelineRoot.SetActive(false);
    }

    private void HandleNightStarted(int day)
    {
        displyaedProgress = 0f;
        SetMarker(0f);
        timelineRoot.SetActive(true);
    }

    private void Update()
    {
        if (!timeManager.IsNight) return;

        float target = timeManager.NightProgress01;

        if(smoothSpeed > 0f)
        {
            displyaedProgress = Mathf.Lerp(displyaedProgress, target, Time.deltaTime * smoothSpeed);
        }
        else
        {
            displyaedProgress = target;
        }

        SetMarker(displyaedProgress);
    }

    private void SetMarker(float p)
    {
        marker.anchorMin = new Vector2(p, 0.5f);
        marker.anchorMax = new Vector2(p, 0.5f);
        marker.anchoredPosition = Vector2.zero;
    }
}