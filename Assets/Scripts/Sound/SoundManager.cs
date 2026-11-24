using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;


public class SoundManager : MonoBehaviour
{
    // 他のスクリプトからBGMManagerにアクセスするためのインスタンス
    public static SoundManager Instance { get; private set; }

    [System.Serializable]
    public class SceneBGM
    {
        public string sceneName;   // 例: "TitleScene"
        public AudioClip clip;
    }

    [Header("BGM")]
    // InspectorからシーンごとのBGMを登録する
    [SerializeField]
    private SceneBGM[] sceneBgms;

    // BGMを切り替える際のフェードにかける時間
    [SerializeField]
    private float fadeDuration = 2f;

    [SerializeField, Range(0f, 1f)]
    private float targetVolume = 0.7f;　// BGMの最終的な音量

    // 2つのAudioSourceを交互に使用することでクロスフェードを行う
    private AudioSource[] sources = new AudioSource[2];
    private int activeIndex = 0;
    private Coroutine fadeRoutine;

    [Header("SE")]
    [SerializeField, Range(0f, 1f)]
    private float seVolume = 1f;

    [Header("AudioMixer")]
    [SerializeField]
    private AudioMixer audioMixer;
    [SerializeField]
    private AudioMixerGroup bgmMixerGroup;
    [SerializeField]
    private AudioMixerGroup battleSeMixerGroup;
    [SerializeField]
    private AudioMixerGroup systemSeMixerGroup;

    // 保存した設定が無いときの初期音量(0〜1)
    private const float DefaultVolume = 0.8f;

    // PlayerPrefsに保存する際のキーの共通部分
    // 例：「Volume_Master」「Volume_BGM」などのキーになる
    private const string PrefsPrefix = "Volume_";

    private AudioSource battleSeSource; // 戦闘中に使うSE用AudioSource
    private AudioSource systemSeSource; // システムSE用AudioSource

    //　仕様頻度が高いSEを設定して専用のメソッドで呼び出す
    [Header("FrequentlySE")]
    [SerializeField]
    private AudioClip decideSE;   // 決定音をInspectorで登録

    [SerializeField]
    private AudioClip StartSE;   // スタート音をInspectorで登録

    private void Awake()
    {
        // Singleton
        // シーンの切り替え時にインスタンスが重複しないようにする
        // 最初のシーンにしか置かないので基本的に使わない
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        // 上記のチェックに用いる
        // SoundManager.Instance.ChangeBGM();という形で呼び出したい
        Instance = this;

        // シーンを跨いでも残す
        DontDestroyOnLoad(gameObject);

        for (int index = 0; index < sources.Length; index++)
        {
            sources[index] = gameObject.AddComponent<AudioSource>();
            sources[index].loop = true;
            sources[index].playOnAwake = false;
            sources[index].volume = 0f;
            // BGM専用のAudioMixerGroupに出力する
            sources[index].outputAudioMixerGroup = bgmMixerGroup;
        }


        // SE専用のAudioSource。Mixerグループごとに1つずつ用意する
        battleSeSource = CreateSeSource(battleSeMixerGroup);
        systemSeSource = CreateSeSource(systemSeMixerGroup);


        // シーンの読み込みが確実に終了したときにOnSceneLoadedを登録し、実行する
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        // AudioMixer.SetFloatはAwake中だと反映されないことがあるのでStartで行う
        ApplyAllSavedVolumes();
    }

    private AudioSource CreateSeSource(AudioMixerGroup group)
    {
        // BGMManagerと同じGameObjectにAudioSourceを追加する
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.loop = false;
        source.playOnAwake = false;
        // 2Dサウンドに設定する
        source.spatialBlend = 0f;
        // 引数で指定されたAudioMixerGroupに出力する
        source.outputAudioMixerGroup = group;

        return source;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    // ここはbootが過ぎたら一個前のBGMが流れている前提となる
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        //foreachで一致したシーンの曲を探す
        foreach (var bgm in sceneBgms)
        {
            if (bgm.sceneName == scene.name)　//クラスのsceneNameと現在のシーンネームを比べる
            {
                ChangeBGM(bgm.clip); //現在のシーンのclipを渡す
                return;
            }
        }
        // 登録のないシーン(bootSceneなど)では何もせず、今のBGMを流し続ける
    }

    public void ChangeBGM(AudioClip clip)
    {
        // すでに同じ曲が流れているなら何もしない
        if (sources[activeIndex].clip == clip && sources[activeIndex].isPlaying)
        {
            return;
        }
        // コルーチン中なら止める
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
        }
        // コルーチンを始める
        fadeRoutine = StartCoroutine(CrossFade(clip));
    }

    // コルーチン
    private IEnumerator CrossFade(AudioClip newClip)
    {
        // 現在のBGMが[0]に入っていたら次は[1]になる
        // 現在のBGMが[1]に入っていたら次は[0]になる
        AudioSource from = sources[activeIndex];
        activeIndex = 1 - activeIndex;
        AudioSource to = sources[activeIndex];

        to.clip = newClip;
        to.volume = 0f;
        to.Play();

        float startVolume = from.volume;
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            float rate = Mathf.Clamp01(timer / fadeDuration); // 0から始めて1に抑えて経過時間を全体の時間で割る
            from.volume = Mathf.Lerp(startVolume, 0f, rate);
            to.volume = Mathf.Lerp(0f, targetVolume, rate);
            yield return null; // １フレームずつ処理を進める
        }

        from.Stop();
        from.volume = 0f;
        to.volume = targetVolume;
        fadeRoutine = null;
    }

    // フェードアウトして停止
    public void Stop(float duration = 1f)
    {
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
        }

        fadeRoutine = StartCoroutine(FadeOut(duration));
    }

    private IEnumerator FadeOut(float duration)
    {
        float[] startVolumes = { sources[0].volume, sources[1].volume };
        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;
            // 計算結果を0以上1f以下の範囲に収める
            float rate = Mathf.Clamp01(timer / duration);

            for (int index = 0; index < sources.Length; index++)
            {
                sources[index].volume = Mathf.Lerp(startVolumes[index], 0f, rate);
            }

            yield return null;
        }

        foreach (var activeSource in sources)
        {
            activeSource.Stop();
            activeSource.volume = 0f;
        }

        fadeRoutine = null;
    }

    /// <summary>
    /// SEを出すためのメソッド、使う先のクラスで、同名のメソッドを基本的に作成する
    /// </summary>
    /// <param name="clip">使用するSE</param>
    /// <param name="volumeScale">音量の割合</param>
    /// <param name="type">SEの種類(戦闘/システム)。何も書かず省略するとシステムSE</param>
    public void PlaySE(AudioClip clip, float volumeScale = 1f, SEType type = SEType.System)
    {
        if (clip == null)
        {
            return;
        }

        AudioSource source =
            (type == SEType.Battle)
            ? battleSeSource
            : systemSeSource;

        source.PlayOneShot(clip, seVolume * volumeScale);
    }

    /// <summary>
    /// 決定SEを鳴らす(引数なしで呼べる)
    /// </summary>
    public void PlayDecideSE()
    {
        PlaySE(decideSE);
    }

    /// <summary>
    /// StartSEを鳴らす(引数なしで呼べる)
    /// </summary>
    public void PlayStartSE()
    {
        PlaySE(StartSE);
    }

    // ---------------------------------------------------------------
    // 音量設定(オプションシーンのスライダーから呼ぶ)
    // ---------------------------------------------------------------

    /// <summary>
    /// 保存されている音量(0〜1)を返す
    /// </summary>
    public float GetVolume(VolumeType type)
    {
        // 指定された音量の種類に対応するPlayerPrefsの値を取得する
        // 保存データが存在しない場合はDefaultVolumeを返す
        return PlayerPrefs.GetFloat(PrefsPrefix + type, DefaultVolume);
    }

    /// <summary>
    /// 音量(0〜1)を設定してMixerに反映し、PlayerPrefsに保存する
    /// </summary>
    public void SetVolume(VolumeType type, float value)
    {
        // 音量が0～1の範囲に収まるように制限する
        value = Mathf.Clamp01(value);
        // 設定した音量をPlayerPrefsに保存する
        PlayerPrefs.SetFloat(PrefsPrefix + type, value);
        // 設定した音量をAudioMixerに反映する
        ApplyVolume(type, value);
    }

    /// <summary>
    /// PlayerPrefsへの書き込みを確定する(スライダーを離したとき/シーンを閉じるときに呼ぶ)
    /// </summary>
    public void SaveVolumes()
    {
        PlayerPrefs.Save();
    }

    // 登録されているすべての音量設定をAudioMixerに反映
    private void ApplyAllSavedVolumes()
    {
        // VolumeTypeに定義されているすべての音量種類を取得する
        foreach (VolumeType type in System.Enum.GetValues(typeof(VolumeType)))
        {
            ApplyVolume(type, GetVolume(type));
        }
    }

    private void ApplyVolume(VolumeType type, float value)
    {
        if (audioMixer == null)
        {
            return;
        }

        // スライダーは線形(0〜1)、MixerはdBなので変換する。0は-80dB(無音)扱い
        float decibel =
            (value <= 0.0001f)
            ? -80f
            : Mathf.Log10(value) * 20f; // 最大0dB

        // 公開パラメータ名は enum名 + "Volume"  例: "MasterVolume"
        // enumの名前と一致する公開パラメータに変換後の音量を設定する
        audioMixer.SetFloat(type + "Volume", decibel);
    }
}