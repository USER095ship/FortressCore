using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardRemovalItemUI : MonoBehaviour
{
    [SerializeField] private Button selectButton;
    [SerializeField] private TMP_Text nameText;
    [Tooltip("レベル表示用")]
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text countText;
    [SerializeField] private RectTransform previewParent;

    public void Setup(CardCount cardCount, CardRemovalShop shop)
    {
        if (selectButton == null)
        {
            Debug.LogError("Select Button が未割り当てです", this);
            return;
        }

        GameObject prefab = cardCount.cardPrefab;

        if (levelText != null)
        {
            levelText.text = "Lv" + cardCount.level;
        }

        if (nameText != null)
        {
            nameText.text = levelText != null ? prefab.name : "[Lv" + cardCount.level + "]" +prefab.name;
        }

        if(countText != null)
        {
            countText.text = "x" + cardCount.count;
        }

        if(previewParent != null)
        {
            CreatePreview(prefab, cardCount.level);
        }

        selectButton.onClick.RemoveAllListeners();
        selectButton.onClick.AddListener(() => shop.SelectCard(cardCount));
    }

    /// <summary>
    /// カード Prefab を見本として生成する。操作はできないようにする
    /// </summary>
    private void CreatePreview(GameObject prefab, int level)
    {
        GameObject preview = Instantiate(prefab, previewParent);

        CardDrag drag = preview.GetComponent<CardDrag>();
        if(drag != null)
        {
            drag.enabled = false;
        }

        // 見本にもレベルを反映する
        CardLevel cardLevel = preview.GetComponent<CardLevel>();
        if(cardLevel != null)
        {
            cardLevel.SetLevel(level);
        }

        CanvasGroup group = preview.GetComponent<CanvasGroup>();
        if(group == null)
        {
            group = preview.AddComponent<CanvasGroup>();
        }
        group.blocksRaycasts = false;
        group.interactable = false;

        RectTransform rect = preview.GetComponent<RectTransform>();
        if(rect != null)
        {
            rect.anchoredPosition = Vector2.zero;
            rect.localRotation = Quaternion.identity;
            rect.localScale = Vector3.one;
        }
    }
}
