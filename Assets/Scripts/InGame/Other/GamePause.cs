using UnityEngine;

/// <summary>
/// Time.timeScaleを一括管理するためのものです
/// 止める理由(遷移・オプション・ゲーム終了)のどれか1つでもあれば0、なければ1
/// 各スクリプトは Time.timeScale を直接触らず、ここのフラグだけを切り替えます
/// </summary>
public static class GamePause
{
    private static bool transition;
    private static bool options;
    private static bool ended;

    public static void SetTransition(bool value) { transition = value; Apply(); }
    public static void SetOptions(bool value) { options = value; Apply(); }
    public static void SetEnded(bool value) { ended = value; Apply(); }

    /// <summary>
    /// シーン開始時に呼ぶ。前回のフラグが残らないようにします
    /// </summary>
    public static void ResetAll()
    {
        transition = false;
        options = false;
        ended = false;
        Apply();
    }

    private static void Apply()
    {
        Time.timeScale = (transition || options || ended) ? 0f : 1f;
    }
}
