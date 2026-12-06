using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    [SerializeField] Item item;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Character c = other.GetComponentInParent<Character>();
            c.AddItem(item);
            Destroy(gameObject);
        }
    }
}
