using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// カードを掴んでいる間、画面の左側にカードの画像と説明を出す
/// </summary>
public class CardInfoPanel : MonoBehaviour
{
    public static CardInfoPanel Instance { get; private set; }

    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Image cardImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text descriptionText;

    private CardDrag owner;

    private void Awake()
    {
        Instance = this;
        if(panelRoot != null)
        {
            panelRoot.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if(Instance == this)
        {
            Instance = null;
        }
    }

    /// <summary>
    /// カードを掴んだ時に呼ぶ
    /// </summary>
    public void Show(CardDrag card)
    {
        if(card == null || panelRoot == null)
        {
            return;
        }

        owner = card;

        CardInfo info = card.GetComponent<CardInfo>();
        CardLevel cardLevel = card.GetComponent<CardLevel>();
        int level = cardLevel != null ? cardLevel.Level : 1;

        if(cardImage != null)
        {
            Image source = card.GetComponent<Image>();
            cardImage.sprite = source != null ? source.sprite : null;
        }

        if(nameText != null)
        {
            nameText.text = info != null ? info.GetName() : card.name.Replace("(Clone)", "").Trim();
        }

        if(levelText !=null)
        {
            levelText.text = "Lv" + level;
        }

        if(descriptionText != null)
        {
            descriptionText.text = info != null ? info.GetDescription(level) : "";
        }

        panelRoot.SetActive(true);
    }

    /// <summary>
    /// カードを離したときに呼ぶ
    /// </summary>
    public void Hide(CardDrag card)
    {
        if(owner != card)
        {
            return;
        }

        owner = null;
        if(panelRoot != null)
        {
            panelRoot.SetActive(false);
        }
    }
}
