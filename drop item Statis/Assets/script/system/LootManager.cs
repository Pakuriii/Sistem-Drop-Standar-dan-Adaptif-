using System.Collections.Generic;
using UnityEngine;

public class LootManager : MonoBehaviour
{
    public static LootManager Instance;

    private int currentDropID = 0;
    public List<Weapon> droppedWeapons = new List<Weapon>();

    void Awake()
    {
        Instance = this;
    }

    public Weapon CreateAndStoreWeapon()
    {
        // Ambil level saat ini
        int currentLevel = LevelManager.Instance.GetCurrentLevel();


        // Generate weapon pakai GA
        Weapon newWeapon = LootGenerator.GenerateWeapon(currentLevel);
        // Tambahkan ID unik
        currentDropID++;
        newWeapon.dropID = currentDropID;

        // Simpan ke list
        droppedWeapons.Add(newWeapon);

        // ⬇️ TAMBAHKAN INI (INI YANG KAMU BUTUH)
        DataLogger.Instance.LogWeapon(currentLevel, newWeapon);

        return newWeapon;
    }

    public void SaveData()
    {
        WeaponSaveData data = new WeaponSaveData();
        data.weapons = droppedWeapons;

        string json = JsonUtility.ToJson(data, true);

        PlayerPrefs.SetString("WeaponSave", json);
        PlayerPrefs.Save();

        Debug.Log("Weapon data saved");
    }

    public void LoadData()
    {
        if (!PlayerPrefs.HasKey("WeaponSave"))
        {
            Debug.Log("No save data found");
            return;
        }

        string json = PlayerPrefs.GetString("WeaponSave");
        WeaponSaveData data = JsonUtility.FromJson<WeaponSaveData>(json);

        droppedWeapons = data.weapons;

        // Supaya ID tidak bentrok
        if (droppedWeapons.Count > 0)
        {
            currentDropID = droppedWeapons[droppedWeapons.Count - 1].dropID;
        }

        Debug.Log("Weapon data loaded. Total: " + droppedWeapons.Count);
    }
}
