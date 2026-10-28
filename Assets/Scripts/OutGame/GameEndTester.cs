using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// 演出確認用のテストスクリプト。完成したら削除してOK。
/// 1キー: 敵タワーを破壊 (GameClear)
/// 2キー: 自分のタワーを破壊 (GameOver)
/// Rキー: シーンを読み込み直してやり直す
/// </summary>
public class GameEndTester : MonoBehaviour
{
    [SerializeField] private Transform playerTower;
    [SerializeField] private Transform enemyTower;

    [SerializeField] private GameObject timeManager;

   

    private void Update()
    {
        if (WasPressed(KeyCode.Alpha1))
        {
            Debug.Log("[Tester] 敵タワー破壊 → GameClear");
            GameEndDirector.Instance.PlayStart(enemyTower);
        }
        else if (WasPressed(KeyCode.Alpha2))
        {
            Debug.Log("[Tester] 自分のタワー破壊 → GameOver");
            GameEndDirector.Instance.PlayStart(playerTower);
        }
        else if (WasPressed(KeyCode.R))
        {
            Time.timeScale = 1f;
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }

       

        
    }

    // 新旧どちらのInput設定でも動くようにしている
    private bool WasPressed(KeyCode key)
    {
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb == null) return false;
        switch (key)
        {
            case KeyCode.Alpha1: return kb.digit1Key.wasPressedThisFrame;
            case KeyCode.Alpha2: return kb.digit2Key.wasPressedThisFrame;
            case KeyCode.R: return kb.rKey.wasPressedThisFrame;
            case KeyCode.E: return kb.eKey.wasPressedThisFrame;

            default: return false;
        }
#else
        return Input.GetKeyDown(key);
#endif
    }
}