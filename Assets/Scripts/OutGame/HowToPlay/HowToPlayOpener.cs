using UnityEngine;

/// <summary>
/// 「遊び方」ボタンにアタッチするだけのスクリプト。
/// タイトルシーン・オプションシーンの両方で同じものを使う
/// ButtonのOnClickに HowToPlayOpener.Open を登録する
/// </summary>
public class HowToPlayOpener : MonoBehaviour
{
    [SerializeField] private GameObject panelPrefab;   // HowToPlayPanelのプレハブ
    [SerializeField] private Transform parent;         // 未設定ならこのボタンのCanvas直下に出す

    private GameObject current;

    public void Open()
    {
        if (current != null) return; // 二重表示防止

        Transform root = parent;
        if (root == null)
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            root = canvas != null ? canvas.rootCanvas.transform : null;
        }

        // Instantiate(プレハブ, 親, false) はプレハブを複製してrootの子にする
        // 第3引数の false は、worldPositionStays を false にするという意味
        // 親を基準にしたローカル座標・サイズを、プレハブに設定した値のままにする
        // UI ではこれを false にするのが基本で、true だと位置やサイズが崩れることがある
        current = Instantiate(panelPrefab, root, false);
        current.transform.SetAsLastSibling(); // 一番手前に表示
    }
}