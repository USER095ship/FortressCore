using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance { get; private set; }

    [System.Serializable]
    public class SceneBGM
    {
        public string sceneName;   // 例: "TitleScene"
        public AudioClip clip;
    }

    [SerializeField] private SceneBGM[] sceneBgms;
    [SerializeField] private float fadeDuration = 2f;
    [SerializeField, Range(0f, 1f)] private float volume = 0.7f;

    private AudioSource[] sources = new AudioSource[2];
    private int activeIndex = 0;
    private Coroutine fadeRoutine;

    private void Awake()
    {
        // singleton
        // シーンの切り替え時にインスタンスが重複しないようにする
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        // BGMが鳴り続ける
        DontDestroyOnLoad(gameObject);

        for (int index = 0; index < sources.Length; index++)
        {
            sources[index] = gameObject.AddComponent<AudioSource>();
            sources[index].loop = true;
            sources[index].playOnAwake = false;
            sources[index].volume = 0f;
        }
        // シーンの読み込みが終了したときにOnSceneLoadedを登録し、実行する
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this) SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        foreach (var bgm in sceneBgms)
        {
            if (bgm.sceneName == scene.name)　//クラスのsceneNameと現在のシーンネームを比べる
            {
                Play(bgm.clip); //クラスのclipを使う
                return;
            }
        }
        // 登録のないシーン(OptionSceneなど)では何もせず、今のBGMを流し続ける
    }

    public void Play(AudioClip clip)
    {
        // すでに同じ曲が流れているなら何もしない
        if (sources[activeIndex].clip == clip && sources[activeIndex].isPlaying) return;

        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(CrossFade(clip));
    }

    private IEnumerator CrossFade(AudioClip newClip)
    {
        AudioSource from = sources[activeIndex];
        activeIndex = 1 - activeIndex;
        AudioSource to = sources[activeIndex];

        to.clip = newClip;
        to.volume = 0f;
        to.Play();

        float startVolume = from.volume;
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            float rate = Mathf.Clamp01(t / fadeDuration);
            from.volume = Mathf.Lerp(startVolume, 0f, rate);
            to.volume = Mathf.Lerp(0f, volume, rate);
            yield return null;
        }

        from.Stop();
        from.volume = 0f;
        to.volume = volume;
        fadeRoutine = null;
    }
}