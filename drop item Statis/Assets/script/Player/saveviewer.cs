using UnityEngine;

public class saveviewer : MonoBehaviour
{
    public void ShowSavedWeapons()
    {
        LootManager.Instance.LoadData();

        if (LootManager.Instance.droppedWeapons.Count == 0)
        {
            Debug.Log("Tidak ada weapon tersimpan");
            return;
        }

        foreach (Weapon w in LootManager.Instance.droppedWeapons)
        {
            Debug.Log(
                "ID: " + w.dropID + 
                " | Tier: " + w.tier +
                " | Type: " + w.weaponType +
                " | ATK: " + w.atk +
                " | HP: " + w.hp +
                " | SPD: " + w.spd
            );
        }
    }
}
