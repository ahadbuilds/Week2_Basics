using UnityEngine;

public class PickupCollect : MonoBehaviour
{
    public GameObject burstPrefab;
    bool collected;
    void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player")) return;
        collected = true;
        Instantiate(burstPrefab, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
