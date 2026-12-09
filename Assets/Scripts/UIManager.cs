using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Image hpFill;
    public TextMeshProUGUI hpTxt;
    public TextMeshProUGUI timerTxt;
    public TextMeshProUGUI scoreTxt;
    public GameObject inventoryPanel;

    public GameObject gameOverPanel;
    public TextMeshProUGUI gmOverScoreTxt;

    public GameObject finishPanel;
    public TextMeshProUGUI finishScoreTxt;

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

    public void UpdateScore(int score)
    {
        scoreTxt.text = "Score: "+ score;
    }

    public void AddInventoryItem(Item item)
    {
        if (item == null)
        {
            Debug.LogError("Cannot display a missing inventory item.", this);
            return;
        }

        if (inventoryPanel == null)
        {
            Debug.LogError("Cannot display the inventory item because the inventory panel is missing.", this);
            return;
        }

        if (item.itemIcon == null)
        {
            Debug.LogError("Cannot display inventory item because it has no icon.", item);
            return;
        }

        GameObject iconObject = new GameObject(item.name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        iconObject.transform.SetParent(inventoryPanel.transform, false);

        Image icon = iconObject.GetComponent<Image>();
        icon.sprite = item.itemIcon;
        icon.preserveAspect = true;
    }

    public void GameOver()
    {
        gameOverPanel.SetActive(true);
        gmOverScoreTxt.text = "Score: "+ GameManager.instance.score;
    }

    public void GameFinish()
    {
        finishPanel.SetActive(true);
        finishScoreTxt.text = "Score: "+ GameManager.instance.score;
    }

    public void Restart()
    {
        Character character = FindFirstObjectByType<Character>(FindObjectsInactive.Include);
        if (character == null)
        {
            Debug.LogError("Cannot restart because the character could not be found.", this);
            return;
        }

        Character.SelectedWeapon = character.use;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Menu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
