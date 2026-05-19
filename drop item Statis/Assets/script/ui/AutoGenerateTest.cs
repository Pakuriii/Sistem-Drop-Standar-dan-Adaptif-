using UnityEngine;

public class AutoGenerateTest : MonoBehaviour
{
    public int dropPerLevel = 20;

    public void GenerateAllData()
    {
        for (int lvl = 1; lvl <= 20; lvl++)
        {
            // Set level
            LevelManager.Instance.SetLevel(lvl);

            for (int i = 0; i < dropPerLevel; i++)
            {
                LootManager.Instance.CreateAndStoreWeapon();
            }

            Debug.Log("Level " + lvl + " selesai generate");
        }

        Debug.Log("SELESAI SEMUA GENERATE 1-20");
    }
}