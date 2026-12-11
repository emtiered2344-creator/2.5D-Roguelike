using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    [SerializeField] Item item;
    public AudioSource itemSound;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            itemSound.Play();
            Character c = other.GetComponentInParent<Character>();
            c.AddItem(item);
            Destroy(gameObject);
        }
    }
}
