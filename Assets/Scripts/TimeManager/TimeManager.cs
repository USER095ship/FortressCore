using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    // 今がどのフェーズなのか
    public enum Phase { Day, Night }
    // 何の理由で夜が明けたのか
    public enum NightEndReason { TimeUp, TowerDestroyed }

    [SerializeField] private Texture2D skyboxNight;                     // 夜のTexture
    [SerializeField] private Texture2D skyboxSunrise;                   // 夜明けの
    [SerializeField] private Texture2D skyboxDay;                       // 昼の
    [SerializeField] private Texture2D skyboxSunset;                    // 夕方の
    // グラデーション
    [SerializeField] private Gradient graddientNightToSunrise;          // 夜のグラデーション
    [SerializeField] private Gradient graddientSunriseToDay;            // 夜明けの
    [SerializeField] private Gradient graddientDayToSunset;             // 昼の
    [SerializeField] private Gradient graddientSunsetToNight;           // 夕方の

    [SerializeField] private Light globalLight;

    [Header("Day / Night")]
    [Tooltip("昼の間、時計を止めておく時刻")]
    [SerializeField] private int dayHour = 12;
    [Tooltip("夜が始まる時刻。ここから夜明け時刻までが夜の制限時間です")]
    [SerializeField] private int nightStartHour = 18;
    [Tooltip("夜明けの時刻。この時間になったら時間切れで夜が終わります")]
    [SerializeField] private int dawnHour = 6;
    [Tooltip("昼→夜、夜→昼の空の切り替えにかける秒数(実時間)")]
    [SerializeField] private float transitionSeconds = 5f;

    [Header("Night Sky Timing")]
    [Tooltip("夕焼け→夜 の切り替えを始める時刻(nightStartHour より後にすること)")]
    [SerializeField] private int sunsetToNightHour = 19;
    [Tooltip("夕焼け→夜 にかけるゲーム内の分数(60 = 1時間)")]
    [SerializeField] private float sunsetToNightMinutes = 60f;

    [Header("Transition")]
    [SerializeField] private TransitionScreen transition;
    [SerializeField] private string nightMessage = "Night is Coming Soon";
    [SerializeField] private string dawnMessage = "The Night Ends";
    [Tooltip("切り替え後に出す文字。{0}が日数に置き換わる")]
    [SerializeField] private string gameStartMessage = "Game Start";
    [SerializeField] private string nightBannerFormat = "{0}Day NightTime";
    [SerializeField] private string dayBannerFormat = "{0}Day DayTime";
    [Header("FinalDay")]
    [Tooltip("この日の夜が終わったらゲームオーバー(0なら無制限)")]
    [SerializeField] private int finalDay = 3;
    [SerializeField] private string finalDayBanner = "FinalDay DayTime";
    [SerializeField] private string finalNightBanner = "FinalDay NightTime";

    /// <summary>最終日の夜が終わった時に呼ばれる(ゲームオーバー用)</summary>
    public event Action<int> OnFinalNightEnded;

    public bool IsFinalDay => finalDay > 0 && days >= finalDay;

    [Tooltip("暗転の開始からバナーが消えるまで、ゲーム全体を止める")]
    [SerializeField] private bool freezeGameDuringTransition = true;
    private bool isTransitioning;                                       // 暗転中は時計を止め、二重の切り替えを防ぐ

    [Header("Time Speed")]
    [Tooltip("1 = original speed (1 game minute per real second). 2 = twice as fast, 0.5 = half speed, 0 = paused.")]
    [SerializeField, Range(0f, 60f)] private float timeSpeed = 1f;

    // Change speed from code or a UI slider: timeManager.TimeSpeed = 5f;
    public float TimeSpeed
    {
        get { return timeSpeed; }                                       // そのままtimeSpeedを返す
        set { timeSpeed = Mathf.Max(0f, value); }                       // 0と入力値で大きいほうで変更する
    }

    // ---- 状態 ----
    public Phase CurrentPhase { get; private set; } = Phase.Day;
    public bool IsNight { get { return CurrentPhase == Phase.Night; } }

    /// <summary>
    /// 夜明けまでの進行度 0～1(UIのゲージ用)。昼は0。
    /// </summary>
    public float NightProgress01
    {
        get
        {
            if (!IsNight) return 0f;
            float total = ((dawnHour - nightStartHour + 24) % 24) * 60f;
            float elapsed = (((hours - nightStartHour + 24) % 24) * 60f) + minutes;
            return Mathf.Clamp01(elapsed / total);
        }
    }

    // ---- イベント ----
    public event Action<int> OnDayStarted;                              // 昼開始(日数)
    public event Action<int> OnNightStarted;                            // 夜開始(日数)
    public event Action<int, NightEndReason> OnNightEnded;              // 夜終了(日数, 理由)

    private int minutes;
    /// <summary>
    /// 分が進むたびにOnMinutesChangeを呼び出す処理です。
    /// </summary>
    public int Minutes
    { get { return minutes; } set { minutes = value; OnMinutesChange(value); } }

    private int hours;
    /// <summary>
    /// 時が変わるたびにOnHoursChangeを呼び出す処理です。
    /// </summary>
    public int Hours
    { get { return hours; } set { hours = value; OnHoursChange(value); } }

    private int days = 1;

    public int Days
    { get { return days; } set { days = value; } }

    private float tempSecond;
    private Texture2D currentSky;
    private Coroutine skyRoutine;

    private void Start()
    {
        // 昼の状態で開始
        hours = dayHour;
        minutes = 0;
        currentSky = skyboxDay;

        var sky = RenderSettings.skybox;
        sky.SetTexture("_Texture1", skyboxDay);
        sky.SetTexture("_Texture2", skyboxDay);
        sky.SetFloat("_Blend", 0);
        globalLight.color = graddientSunriseToDay.Evaluate(1f);
        RenderSettings.fogColor = globalLight.color;

        if (transition != null)
        {
            isTransitioning = true;
            transition.SetCovered(gameStartMessage);
            StartCoroutine(GameStartRoutine());
        }

        if (OnDayStarted != null)
        {
            OnDayStarted.Invoke(days);
        }
    }

    public void Update()
    {
        // 昼は時計を止める(時間制限なし)
        if (CurrentPhase != Phase.Night || isTransitioning) return;
        // tempSecondに経過時間*timeSpeedを保管します
        tempSecond += Time.deltaTime * timeSpeed;

        // while (not if) so very high speeds can pass several minutes in one frame
        // tempSecondが1以上になったとき、Minutesを1進め、tempSecondを1減らします。
        while (tempSecond >= 1f)
        {
            Minutes += 1;
            tempSecond -= 1f;

            // 夜明け到達 = 時間切れ
            if (hours == dawnHour)
            {
                EndNight(NightEndReason.TimeUp);
                break;
            }
        }
    }

    // ===== 外部から呼ぶAPI =====

    /// <summary>
    /// 昼→夜へと遷移する処理です。
    /// </summary>
    public void StartNight()
    {
        if (CurrentPhase != Phase.Day || isTransitioning) return;
        StartCoroutine(StartNightRoutine());
    }

    /// <summary>
    /// 夜から即座に夜明けにする処理です。時間経過以外で夜が明けるときに呼び出してください(テストだとタワー破壊)
    /// </summary>
    public void NotifyTowerDestroyed()
    {
        if (CurrentPhase != Phase.Night || isTransitioning) return;
        // EndNight(NightEndReason.TowerDestroyed);
    }

    // ===== 内部処理 =====

    private string GetBannerText(bool night)
    {
        if (IsFinalDay) return night ? finalNightBanner : finalDayBanner;
        return string.Format(night ? nightBannerFormat : dayBannerFormat, days);
    }

    /// <summary>
    /// ゲーム開始時の暗転解除とバナー表示
    /// </summary>
    private IEnumerator GameStartRoutine()
    {
        yield return null;
        Freeze();

        yield return transition.Uncover();
        yield return transition.ShowBanner(string.Format(dayBannerFormat, days));

        Unfreeze();
        isTransitioning = false;
    }

    // ===== 昼夜の切り替え =====

    private IEnumerator StartNightRoutine()
    {
        isTransitioning = true;
        Freeze();

        if (transition != null) yield return transition.Cover(nightMessage);

        // ----- 画面が隠れている間に切り替える -----
        CurrentPhase = Phase.Night;
        minutes = 0;
        tempSecond = 0f;
        hours = nightStartHour;                                         // イベントを飛ばして直接セット(空は下で切り替える)

        PlaySky(SkyTransition(skyboxDay, skyboxSunset, graddientDayToSunset, transitionSeconds, false));
        if (OnNightStarted != null)
        {
            OnNightStarted.Invoke(days);
        }
        // ------------------------------------------

        if (transition != null)
        {
            yield return transition.Uncover();
            yield return transition.ShowBanner(GetBannerText(true));
        }

        Unfreeze();
        isTransitioning = false;
    }

    /// <summary>
    /// 夜を終える処理です
    /// </summary>
    private void EndNight(NightEndReason reason)
    {
        if (isTransitioning) return;
        StartCoroutine(EndNightRoutine(reason));
    }

    private IEnumerator EndNightRoutine(NightEndReason reason)
    {
        isTransitioning = true;
        Freeze();

        bool isFinalNight = IsFinalDay;

        if (transition != null) yield return transition.Cover(dawnMessage);

        // ----- 画面が隠れている間に切り替える -----
        CurrentPhase = Phase.Day;

        // 先に夜の終了を通知(モンスター消去・報酬処理など)
        if (OnNightEnded != null)
        {
            OnNightEnded.Invoke(days, reason);
        }

        if(isFinalNight)
        {
            if (transition != null) yield return transition.Uncover();

            // ゲームオーバーの状態を確定してから Unfreeze する(止めたままにする)
            if(OnFinalNightEnded != null)
            {
                OnFinalNightEnded.Invoke(days);
            }

            Unfreeze();
            yield break;
        }

        days++;
        minutes = 0;
        tempSecond = 0f;
        hours = dayHour;                                                // 昼は時計停止
        Debug.Log($"夜を終了します。終了理由:[{reason}]");

        PlaySky(DawnSequence());
        if (OnDayStarted != null)
        {
            OnDayStarted.Invoke(days);
        }
        // ------------------------------------------

        if (transition != null)
        {
            yield return transition.Uncover();
            yield return transition.ShowBanner(string.Format(dayBannerFormat, days));
        }

        Unfreeze();
        isTransitioning = false;
    }

    // ===== ゲームの停止/再開 =====

    private void Freeze()
    {
        if (freezeGameDuringTransition)
        {
            GamePause.SetTransition(true);
        }
    }

    private void Unfreeze()
    {
        if (freezeGameDuringTransition)
        {
            GamePause.SetTransition(false);
        }
    }

    // ===== 時刻の更新 =====

    /// <summary>
    /// 分が変わる度の処理です。
    /// </summary>
    private void OnMinutesChange(int value)
    {
        // 光源(太陽)を現実の時計のように少しずつ回転させる処理
        globalLight.transform.Rotate(Vector3.up, (1f / (1440f / 4f)) * 360f, Space.World);
        // 60分になったら1時間経過させ、分を0にする
        if (value >= 60)
        {
            Debug.Log($"現在時間:{Hours}です");
            Hours++;
            minutes = 0;
        }
        // 24時間になったら1日経過させ、時間を0にする
        if (Hours >= 24)
        {
            Hours = 0;
        }
    }

    /// <summary>
    /// 時間が変わる度の処理です。
    /// </summary>
    private void OnHoursChange(int value)
    {
        if (value == sunsetToNightHour)
        {
            PlaySky(SkyTransition(skyboxSunset, skyboxNight, graddientSunsetToNight, sunsetToNightMinutes, true));
        }
    }

    // ===== 空・ライトの切り替え =====

    /// <summary>
    /// 空を切り替える処理です。
    /// </summary>
    private void PlaySky(IEnumerator routine)
    {
        // 前の遷移が残っていたら止める(スカイボックスの取り合い防止)
        if (skyRoutine != null) StopCoroutine(skyRoutine);
        skyRoutine = StartCoroutine(routine);
    }

    /// <summary>
    /// 昼の空へと切り替える処理です
    /// </summary>
    private IEnumerator DawnSequence()
    {
        yield return SkyTransition(currentSky, skyboxSunrise, graddientNightToSunrise, transitionSeconds, false);
        yield return SkyTransition(skyboxSunrise, skyboxDay, graddientSunriseToDay, transitionSeconds, false);
    }

    /// <summary>
    /// 空の切り替えと光源の切り替えを滑らかに行う処理です。
    /// </summary> 
    /// <param name="scaleBySpeed">true:ゲーム内時間(timeSpeedに連動) / false:実時間で進む</param>
    private IEnumerator SkyTransition(Texture2D a, Texture2D b, Gradient gradient, float time, bool scaleBySpeed)
    {
        var sky = RenderSettings.skybox;
        sky.SetTexture("_Texture1", a);
        sky.SetTexture("_Texture2", b);
        sky.SetFloat("_Blend", 0);

        float i = 0f;
        while (i < time)
        {
            float multiplier;
            if (scaleBySpeed)
            {
                multiplier = timeSpeed;
            }
            else
            {
                multiplier = 1f;
            }

            i += Time.deltaTime * multiplier;

            float t = i / time;
            sky.SetFloat("_Blend", t);
            globalLight.color = gradient.Evaluate(t);
            RenderSettings.fogColor = globalLight.color;

            yield return null;
        }

        sky.SetTexture("_Texture1", b);
        sky.SetFloat("_Blend", 0);
        globalLight.color = gradient.Evaluate(1f);
        RenderSettings.fogColor = globalLight.color;
        currentSky = b;
    }
}