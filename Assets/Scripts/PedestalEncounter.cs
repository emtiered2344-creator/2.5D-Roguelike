using UnityEngine;

public class PedestalEncounter : MonoBehaviour
{
    public RoomBehavior rB;
    public GameObject difficultyMenu;
    Character nearbyCharacter;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            nearbyCharacter = other.GetComponentInParent<Character>();
            if (nearbyCharacter != null)
            {
                nearbyCharacter.Interacted += StartEncounter;
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && nearbyCharacter != null)
        {
            nearbyCharacter.Interacted -= StartEncounter;
            nearbyCharacter = null;
        }
    }

    void OnDisable()
    {
        if (nearbyCharacter != null)
        {
            nearbyCharacter.Interacted -= StartEncounter;
            nearbyCharacter = null;
        }
    }

    void StartEncounter()
    {
        if (rB.isFinal)
        {
            rB.StartEncounter();
            return;
        }

        difficultyMenu.SetActive(true);
    }
}
