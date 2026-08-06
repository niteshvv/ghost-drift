using TMPro;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GhostMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float acceleration = 8f;
    [SerializeField] private float maxSpeed = 6f;
    [SerializeField] private float turnSpeed = 5f;

    [SerializeField] private Animator animator;

    [SerializeField] private GameObject instructionsUI;
    [SerializeField] private TextMeshProUGUI scoreText;

    private Rigidbody rb;
    private Vector3 targetDirection;

    private bool isMoving = false;

    private bool isDead = false;

    void Start()
    {
        instructionsUI.SetActive(true);
        scoreText.text = "";
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        targetDirection = transform.forward;
    }

    void Update()
    {
        if (isDead)
            return;

        if (Input.GetMouseButtonDown(0)) {
            SetTargetDirection();
            if (!isMoving) {
                isMoving = true;
                instructionsUI.SetActive(false);
                scoreText.text = "Score: 0";
                GameManager.Instance.StartTimer();
            }
        }
    }

    void FixedUpdate() {

        if (!isMoving)
            return;

        // Rotate smoothly
        Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
        rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, turnSpeed * Time.fixedDeltaTime));

        // Accelerate in facing direction
        rb.linearVelocity += transform.forward * acceleration * Time.fixedDeltaTime;

        // Clamp speed
        if (rb.linearVelocity.magnitude > maxSpeed) {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
    }

    void SetTargetDirection() {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        Plane plane = new Plane(Vector3.up, Vector3.zero);

        if (plane.Raycast(ray, out float distance)) {
            Vector3 point = ray.GetPoint(distance);

            targetDirection = point - transform.position;
            targetDirection.y = 0f;

            if (targetDirection != Vector3.zero) {
                targetDirection.Normalize();
            }
        }
    }

    public void StopMovement() {
        animator.SetTrigger("FireDeath");
        isMoving = false;
        rb.linearVelocity = rb.linearVelocity.normalized * 0f;
        isDead = true;
    }
}
