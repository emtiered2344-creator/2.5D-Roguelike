using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int score;
    

    void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }

    void Update()
    {
        UIManager.instance.UpdateScore(score);
    }
    public void AddScore(int score)
    {
        this.score += score;
    }

}
