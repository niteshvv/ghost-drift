using UnityEngine;

public class DeathZone : MonoBehaviour
{
    [SerializeField] private bool isFire;
    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) {
            if (isFire) {
                GameManager.Instance.GameOver(2);
            } else {
                GameManager.Instance.GameOver(3);
            }
        }
    }
}
