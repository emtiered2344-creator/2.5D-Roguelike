using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Image hpFill;
    public TextMeshProUGUI hpTxt;
    public TextMeshProUGUI timerTxt;
    public TextMeshProUGUI scoreTxt;

    public static UIManager instance;
    void Awake()
    {
        if(instance == null)
        {
            instance = this;
            timerTxt.gameObject.SetActive(false);
        }
    }

    public void UpdateTimer(float time)
    {
        int totalSeconds = Mathf.Max(0, Mathf.FloorToInt(time));
        timerTxt.text = $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
    }

    public void UpdateHealth(float hp, float Maxhp)
    {
        hpFill.fillAmount = hp/Maxhp;
        hpTxt.text = Mathf.RoundToInt(hp).ToString() + " / " +Mathf.RoundToInt(Maxhp).ToString();
    }
}
