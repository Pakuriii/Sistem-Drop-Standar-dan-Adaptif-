using UnityEngine;

public class ChestInput : MonoBehaviour
{
    private bool isOpened = false;

    [SerializeField] private GameObject lootPanel;
    [SerializeField] private Animator animator;

    public void Interact()
    {
        if (!isOpened)
        {
            // OPEN
            isOpened = true;

            if (lootPanel != null)
                lootPanel.SetActive(true);

            animator.SetTrigger("OpenChest");

            Debug.Log("Chest dibuka!");
        }
        else
        {
            // CLOSE
            isOpened = false;

            if (lootPanel != null)
                lootPanel.SetActive(false);

            animator.SetTrigger("CloseChest");

            Debug.Log("Chest ditutup!");
        }
    }

}