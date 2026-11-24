using UnityEngine;

/// <summary>
/// 「遊び方」ボタンにアタッチするだけのスクリプト
/// タイトルシーン・オプションシーンで同じものを使う
/// ButtonのOnClickに HowToPlayOpener.Open を登録する
/// </summary>
public class HowToPlayOpener : MonoBehaviour
{
    [SerializeField]
    private GameObject panelPrefab;   // HowToPlayPanelのプレハブ
    [SerializeField]
    private Transform parent;         // 未設定ならこのボタンのCanvas直下に出す

    private GameObject current;

    [Header("SE")]
    [SerializeField]
    private AudioClip hitSE; // 使用するSE
    [SerializeField, Range(0f, 1f)]
    private float seVolume = 1f;　// 音量の割合

    public void Open()
    {
        if (current != null)
            return; // 二重表示防止

        Transform root = parent;

        if (root == null)
        {
            Canvas canvas = GetComponentInParent<Canvas>();// 親方向に探してcanvasを取得する

            root =
                canvas != null
                ? canvas.rootCanvas.transform // そのCanvasが属している、一番上の親Canvasを取得する
                : null;
        }

        // Instantiate(プレハブ, 親, false) はプレハブを複製してrootの子にする
        // 第3引数の false は、worldPositionStays を false にするという意味
        // ↓
        // 親を基準にしたローカル座標・サイズを、プレハブに設定した値のままにすることができる
        // UI ではこれを false にするのが基本で、true だと位置やサイズが崩れることがある
        current = Instantiate(panelPrefab, root, false);

        current.transform.SetAsLastSibling(); // 一番手前に表示

        PlaySE(hitSE);
    }

    /// <summary>
    /// システムSE用
    /// typeを省いている
    /// SEを出すためのメソッド、BGMMangerの同名のメソッドを使用する
    /// </summary>
    /// <param name="clip">使用するSE</param>
    private void PlaySE(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        if (SoundManager.Instance == null)
        {
            return;
        }

        SoundManager.Instance.PlaySE(clip, seVolume);
    }
}