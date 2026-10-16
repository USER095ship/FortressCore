using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardRemovalItemUI : MonoBehaviour
{
    [SerializeField] private Button selectButton;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text countText;
    [SerializeField] private RectTransform previewParent;

    public void Setup(CardCount cardCount, CardRemovalShop shop)
    {
        if (selectButton == null) Debug.LogError("Select Button が未割り当てです", this);

        GameObject prefab = cardCount.cardPrefab;

        if(nameText != null)
        {
            nameText.text = prefab.name;
        }

        if(countText != null)
        {
            countText.text = "x" + cardCount.count;
        }

        if(previewParent != null)
        {
            CreatePreview(prefab);
        }

        selectButton.onClick.RemoveAllListeners();
        selectButton.onClick.AddListener(() => shop.SelectCard(prefab));
    }

    /// <summary>
    /// カード Prefab を見本として生成する。操作はできないようにする
    /// </summary>
    private void CreatePreview(GameObject prefab)
    {
        GameObject preview = Instantiate(prefab, previewParent);

        CardDrag drag = preview.GetComponent<CardDrag>();
        if(drag != null)
        {
            drag.enabled = false;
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
