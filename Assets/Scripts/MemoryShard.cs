using UnityEngine;

public class MemoryShard : MonoBehaviour
{
    [SerializeField] private bool isPainfulMemory;

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) {

            if (isPainfulMemory) {
                GameManager.Instance.CollectMemory(20);
            } else {
                GameManager.Instance.CollectMemory(50);
            }

            Destroy(gameObject);
        }
    }
}
