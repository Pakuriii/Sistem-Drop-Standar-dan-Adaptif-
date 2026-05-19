using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Vector2 movement;
    private Rigidbody2D rb;
    private Animator animator; 

    [SerializeField] private float speed = 5f;

    [Header("Interaction Settings")]
    [SerializeField] private float interactRange = 1.5f;
    [SerializeField] private float uiRange = 1.5f;

    [SerializeField] private GameObject interactUI;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>(); 
    }

    private void OnMove(InputValue value)
    {
        movement = value.Get<Vector2>();

        // 🔥 UPDATE ANIMASI
        animator.SetFloat("InputX", movement.x);
        animator.SetFloat("InputY", movement.y);

        animator.SetBool("IsWalking", movement != Vector2.zero);

        if (movement != Vector2.zero)
        {
            animator.SetFloat("LastInputX", movement.x);
            animator.SetFloat("LastInputY", movement.y);
        }
    }

    private void Update()
    {
        // === UI DETECTION ===
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, uiRange);

        bool foundChest = false;

        foreach (Collider2D hit in hits)
        {
            if (hit.GetComponent<ChestInput>() != null)
            {
                foundChest = true;
                break;
            }
        }

        if (interactUI != null)
            interactUI.SetActive(foundChest);
    }

    private void OnInteract()
    {
        Debug.Log("TOMBOL E DITEKAN");

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRange);

        foreach (Collider2D hit in hits)
        {
            ChestInput chest = hit.GetComponent<ChestInput>();

            if (chest != null)
            {
                Debug.Log("Chest ditemukan: " + hit.name);
                chest.Interact();
                break;
            }
        }
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, uiRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, interactRange);
    }
}