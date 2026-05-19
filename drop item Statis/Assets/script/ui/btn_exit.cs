using UnityEngine;

public class Btn_exit : MonoBehaviour
{
    [SerializeField] private GameObject lootPanel;
    public void CloseLootPanel()
    {
        
        lootPanel.SetActive(false);
        Debug.Log("Loot panel ditutup!");
    }
}