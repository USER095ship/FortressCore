using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// オプションシーンの音量スライダーにアタッチする。
/// インスペクターの VolumeType で Master/BGM/BattleSE/SystemSE を切り替えられる
/// </summary>
[RequireComponent(typeof(Slider))]
public class OptionVolumeSlider : MonoBehaviour
{
    [SerializeField]
    private VolumeType volumeType;

    [SerializeField]
    private TMP_Text valueText; //パーセント表示

    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
    }

    private void OnEnable()
    {
        if (SoundManager.Instance == null)
        {
            // Bootシーンを経由せずOptionシーンを直接再生した場合
            Debug.LogWarning("BGMManagerが見つかりません。BootSceneから起動してください。");
            return;
        }

        // 保存されている値をcurrentへ
        float current = SoundManager.Instance.GetVolume(volumeType);

        // イベントを通知しないでスライダーに反映
        slider.SetValueWithoutNotify(current);

        UpdateText(current);

        // スライダーが変わったときイベントonValueChangedが行われる
        slider.onValueChanged.AddListener(OnValueChanged);
    }

    private void OnDisable()
    {
        slider.onValueChanged.RemoveListener(OnValueChanged);

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.SaveVolumes();
        }
    }

    private void OnValueChanged(float value)
    {
        if (SoundManager.Instance == null)
        {
            return;
        }

        SoundManager.Instance.SetVolume(volumeType, value);

        UpdateText(value);
    }

    private void UpdateText(float value)
    {
        if (valueText != null)
        {
            // 音量を１００倍して％にして四捨五入して文字列に変換する
            valueText.text = Mathf.RoundToInt(value * 100f).ToString();
        }
    }
}