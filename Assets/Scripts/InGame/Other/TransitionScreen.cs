using UnityEngine;
using System.Collections;
using TMPro;

/// <summary>
/// 昼夜切り替え用の暗転画面
/// Cover で画面を隠し、Uncoverで元に戻します
/// </summary>
public class TransitionScreen : MonoBehaviour
{
    [Header("暗転")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TMP_Text messageText;

    [Header("暗転の時間(秒)")]
    [SerializeField] private float fadeTime = 0.6f;
    [Tooltip("暗転しきったあと、文字を見せておく時間")]
    [SerializeField] private float holdTime = 1.0f;

    [Header("切り替え後のバナー")]
    [SerializeField] private CanvasGroup bannerGroup;
    [SerializeField] private TMP_Text bannerText;
    [SerializeField] private float bannerFadeIn = 0.4f;
    [SerializeField] private float bannerHold = 1.5f;
    [SerializeField] private float bannerFadeOut = 0.6f;

    private Coroutine bannerRoutine;

    private void Awake()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;

        if(bannerGroup != null)
        {
            bannerGroup.alpha = 0f;
            bannerGroup.blocksRaycasts = false;
        }
    }

    /// <summary>
    /// フェードなしで、すぐに暗転状態にします(ゲーム開始時用)
    /// </summary>
    public void SetCovered(string message)
    {
        messageText.text = message;
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts |= true;
    }

    /// <summary>
    /// 画面を隠す(暗転する)。終わるまで待てます
    /// </summary>
    public IEnumerator Cover(string message)
    {
        if (bannerGroup != null) bannerGroup.alpha = 0f;

        messageText.text = message;
        canvasGroup.blocksRaycasts = true;          // 暗転中は操作を受け付けない
        yield return Fade(canvasGroup, 0f, 1f, fadeTime);
    }

    /// <summary>
    /// 少し待ってから、画面を元に戻す
    /// </summary>
    public IEnumerator Uncover()
    {
        yield return new WaitForSecondsRealtime(holdTime);
        yield return Fade(canvasGroup, 1f, 0f, fadeTime);
        canvasGroup.blocksRaycasts = false;
    }

    /// <summary>
    /// 切り替え後の画面に文字を出す。待たずにすぐに戻る
    /// </summary>
    public IEnumerator ShowBanner(string message)
    {
        if (bannerGroup == null || bannerText == null) yield break;

        bannerText.text = message;

        yield return Fade(bannerGroup, 0f, 1f, bannerFadeIn);
        yield return new WaitForSecondsRealtime(bannerHold);
        yield return Fade(bannerGroup, 1f, 0f, bannerFadeOut);
    }

    private IEnumerator Fade(CanvasGroup group, float from, float to, float time)
    {
        for(float t = 0f; t < time; t += Time.unscaledDeltaTime)
        {
            group.alpha = Mathf.Lerp(from, to, t / time);
            yield return null;
        }
        group.alpha = to;
    }
}
