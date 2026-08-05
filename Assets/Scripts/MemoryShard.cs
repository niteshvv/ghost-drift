using UnityEngine;

public class MemoryShard : MonoBehaviour
{
    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) {
            GameManager.Instance.CollectMemory();

            Destroy(gameObject);
        }
    }
}
