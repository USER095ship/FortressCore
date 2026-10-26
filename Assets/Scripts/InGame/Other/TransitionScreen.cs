using UnityEngine;
using System.Collections;
using TMPro;

/// <summary>
/// ’‹–éØ‚è‘Ö‚¦—p‚ÌˆÃ“]‰æ–Ê
/// Cover ‚Å‰æ–Ê‚ğ‰B‚µAUncover‚ÅŒ³‚É–ß‚µ‚Ü‚·
/// </summary>
public class TransitionScreen : MonoBehaviour
{
    [Header("ˆÃ“]")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TMP_Text messageText;

    [Header("ˆÃ“]‚ÌŠÔ(•b)")]
    [SerializeField] private float fadeTime = 0.6f;
    [Tooltip("ˆÃ“]‚µ‚«‚Á‚½‚ ‚ÆA•¶š‚ğŒ©‚¹‚Ä‚¨‚­ŠÔ")]
    [SerializeField] private float holdTime = 1.0f;

    [Header("Ø‚è‘Ö‚¦Œã‚Ìƒoƒi[")]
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
    /// ‰æ–Ê‚ğ‰B‚·(ˆÃ“]‚·‚é)BI‚í‚é‚Ü‚Å‘Ò‚Ä‚Ü‚·
    /// </summary>
    public IEnumerator Cover(string message)
    {
        if (bannerGroup != null) bannerGroup.alpha = 0f;

        messageText.text = message;
        canvasGroup.blocksRaycasts = true;          // ˆÃ“]’†‚Í‘€ì‚ğó‚¯•t‚¯‚È‚¢
        yield return Fade(canvasGroup, 0f, 1f, fadeTime);
    }

    /// <summary>
    /// ­‚µ‘Ò‚Á‚Ä‚©‚çA‰æ–Ê‚ğŒ³‚É–ß‚·
    /// </summary>
    public IEnumerator Uncover()
    {
        yield return new WaitForSecondsRealtime(holdTime);
        yield return Fade(canvasGroup, 1f, 0f, fadeTime);
        canvasGroup.blocksRaycasts = false;
    }

    /// <summary>
    /// Ø‚è‘Ö‚¦Œã‚Ì‰æ–Ê‚É•¶š‚ğo‚·B‘Ò‚½‚¸‚É‚·‚®‚É–ß‚é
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
