using UnityEngine;
using UnityEngine.UI;
public class UIManager : MonoBehaviour
{
    [SerializeField]
    private Sprite[] numbers;

    [SerializeField]
    private Sprite[] redNumbers;

    [SerializeField]
    private Image Number100;

    [SerializeField]
    private Image Number10;

    [SerializeField]
    private Image Number1;

    [SerializeField]
    private Image Number01;

    [SerializeField]
    private GameObject gameClearText;

    [SerializeField]
    private Image RedNumber100;

    [SerializeField]
    private Image RedNumber10;

    [SerializeField]
    private Image RedNumber1;

    [SerializeField]
    private GameObject menuPanel;

    private void Start()
    {
        menuPanel.SetActive(false);
    }
    public void GameClearDisplay()
    {
        gameClearText.SetActive(true);
    }

    public void ProgressUpdate(int id, int max)
    {
        float progress = (float)id / max * 100;
        int progress10 = Mathf.RoundToInt(progress * 10);

        int number01 = progress10 % 10;
        int number1 = (progress10 / 10) % 10;
        int number10 = (progress10 / 100) % 10;
        int number100 = progress10 / 1000;
        
        if(number100 == 0)
        {
            Number100.gameObject.SetActive(false);
            if(number10 == 0)
            {
                Number10.gameObject.SetActive(false);
            }
            else
            {
                Number10.sprite = numbers[number10];
                Number10.gameObject.SetActive(true);
            }
        }
        else
        {
            Number100.sprite = numbers[number100];
            Number100.gameObject.SetActive(true);
            Number10.sprite = numbers[number10];
            Number10.gameObject.SetActive(true);
        }
        Number1.sprite = numbers[number1];
        Number01.sprite = numbers[number01];
    }
    public void MissCountUpdate()
    {
        int redNumber1 = GameSession.Instance.MissCount % 10;
        int redNumber10 = (GameSession.Instance.MissCount / 10) % 10;
        int redNumber100 = GameSession.Instance.MissCount / 100;

        RedNumber100.sprite = redNumbers[redNumber100];
        RedNumber10.sprite = redNumbers[redNumber10];
        RedNumber1.sprite = redNumbers[redNumber1];

        RedNumber100.gameObject.SetActive(redNumber100 != 0);
        RedNumber10.gameObject.SetActive(redNumber100 != 0 || redNumber10 != 0);
    }
    public void MenuOpen()
    {
        menuPanel.SetActive(true);
    }
    public void MenuClose()
    {
        menuPanel.SetActive(false);
    }
}
