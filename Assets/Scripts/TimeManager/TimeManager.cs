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
    public bool IsNight { get { return CurrentPhase == Phase.Night; }  }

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

    private int hours = 5;
    /// <summary>
    /// 時が変わるたびにOnHoursChangeを呼び出す処理です。
    /// </summary>
    public int Hours
    { get { return hours; } set { hours = value; OnHoursChange(value); } }

    private int days = 1;

    public int Days
    { get { return days; } set { days = value; } }

    private float tempSecond;

    public void Update()
    {
        // tempSecondに経過時間*timeSpeedを保管します
        tempSecond += Time.deltaTime * timeSpeed;

        // while (not if) so very high speeds can pass several minutes in one frame
        // tempSecondが1以上になったとき、Minutesを1進め、tempSecondを1減らします。
        while (tempSecond >= 1f)
        {
            Minutes += 1;
            tempSecond -= 1f;
        }
    }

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
            Hours++;
            minutes = 0;
        }
        // 24時間になったら1日経過させ、時間を0にする
        if (Hours >= 24)
        {
            Hours = 0;
            Days++;
        }
    }

    /// <summary>
    /// 時間が変わる度の処理です。
    /// </summary>
    private void OnHoursChange(int value)
    {
        // 6,8,18,22の時間帯でゆっくりと空の見た目と光の色を変える処理です。
        if (value == 6)
        {
            StartCoroutine(LerpSkybox(skyboxNight, skyboxSunrise, 10f));
            StartCoroutine(LerpLight(graddientNightToSunrise, 10f));
        }
        else if (value == 8)
        {
            StartCoroutine(LerpSkybox(skyboxSunrise, skyboxDay, 10f));
            StartCoroutine(LerpLight(graddientSunriseToDay, 10f));
        }
        else if (value == 18)
        {
            StartCoroutine(LerpSkybox(skyboxDay, skyboxSunset, 10f));
            StartCoroutine(LerpLight(graddientDayToSunset, 10f));
        }
        else if (value == 22)
        {
            StartCoroutine(LerpSkybox(skyboxSunset, skyboxNight, 10f));
            StartCoroutine(LerpLight(graddientSunsetToNight, 10f));
        }
    }

    // "time" is measured in game seconds, so the sky transition speeds up / slows down with timeSpeed
    // 空の見た目を滑らかに切り替えるコルーチンです。
    private IEnumerator LerpSkybox(Texture2D a, Texture2D b, float time)
    {
        RenderSettings.skybox.SetTexture("_Texture1", a);
        RenderSettings.skybox.SetTexture("_Texture2", b);
        RenderSettings.skybox.SetFloat("_Blend", 0);
        // 2枚の画像を少しずつ混ぜ合わせながら、片方からもう片方へクロスフェードさせます
        for (float i = 0; i < time; i += Time.deltaTime * timeSpeed)
        {
            RenderSettings.skybox.SetFloat("_Blend", i / time);
            yield return null;
        }
        RenderSettings.skybox.SetTexture("_Texture1", b);
    }

    // 光の色を滑らかに切り替えるコルーチンです。
    private IEnumerator LerpLight(Gradient lightGradient, float time)
    {
        for (float i = 0; i < time; i += Time.deltaTime * timeSpeed)
        {
            globalLight.color = lightGradient.Evaluate(i / time);
            RenderSettings.fogColor = globalLight.color;
            yield return null;
        }
    }
}