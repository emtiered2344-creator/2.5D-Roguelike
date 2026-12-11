using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioClip sword;
    public AudioClip staff;
    public AudioClip range;
    public AudioClip hit;
    public AudioClip itemPickup;
    public AudioClip encounterFinish;

    public static SoundManager instance;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
}
