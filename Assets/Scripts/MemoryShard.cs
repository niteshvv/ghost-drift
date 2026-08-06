using UnityEngine;

public class MemoryShard : MonoBehaviour
{
    [SerializeField] private bool isPainfulMemory;

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) {
            GameManager.Instance.CollectMemory(isPainfulMemory);

            Destroy(gameObject);
        }
    }
}
