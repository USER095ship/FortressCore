using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// デッキ表示の1行に付ける。レベルの表示と、合成ボタンを担当する。
/// </summary>
public class DeckEntryMergeUI : MonoBehaviour
{
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private Button mergeButton;
    [Tooltip("ボタンの文字(任意)。「Merge(2/3)」のように、今の枚数/必要枚数を出す")]
    [SerializeField] private TMP_Text mergeButtonText;

    private CardCount card;
    private DeckViewUI owner;

    public void Setup(CardCount cc, DeckViewUI view, bool canMerge, int needed, int maxLevel)
    {
        card = cc;
        owner = view;

        bool atMax = cc.level >= maxLevel;

        if(levelText != null)
        {
            levelText.text = atMax ? $"Lv{cc.level} (MAX)" : $"Lv{cc.level}";
        }

        if(mergeButton == null)
        {
            return;
        }

        mergeButton.gameObject.SetActive(!atMax);
        mergeButton.interactable = canMerge;
        mergeButton.onClick.RemoveAllListeners();
        mergeButton.onClick.AddListener(OnMergeClicked);

        if(mergeButtonText != null)
        {
            mergeButtonText.text = $"Merge ({cc.count}/{needed})";
        }
    }

    private void OnMergeClicked()
    {
        if(owner != null)
        {
            owner.RequestMerge(card);
        }
    }
}
