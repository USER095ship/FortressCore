using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class HowToPlayUI : MonoBehaviour
{
    [SerializeField] private Image pageImage;
    [SerializeField] private Sprite[] pages;
    [SerializeField] private TMP_Text pageText;

    private int currentPage = 0;

    private void Start()
    {
        ShowPage();
    }

    public void NextPage()
    {
        if (currentPage < pages.Length - 1)
        {
            currentPage++;
            ShowPage();
        }
    }

    public void PreviousPage()
    {
        if (currentPage > 0)
        {
            currentPage--;
            ShowPage();
        }
    }

    private void ShowPage()
    {
        if (pages == null || pages.Length == 0)
            return;

        pageImage.sprite = pages[currentPage];
        pageText.text =
            $"{currentPage + 1} / {pages.Length}";
    }

  
}
