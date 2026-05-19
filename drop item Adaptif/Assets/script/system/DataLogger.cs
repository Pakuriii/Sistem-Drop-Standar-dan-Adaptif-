using System.IO;
using UnityEngine;

public class DataLogger : MonoBehaviour
{
    public static DataLogger Instance;

    private string filePath;

    void Awake()
    {
        Instance = this;
    }

    public void SetFileName(string fileName)
    {
        filePath = Application.persistentDataPath + "/" + fileName + ".csv";

        // bikin header kalau file belum ada
        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath, "Level,Death,DropID,WeaponType,ATK,HP,SPD\n");
        }

        Debug.Log("CSV Path: " + filePath);
    }

    public void LogWeapon(int level, Weapon w)
    {
        if (string.IsNullOrEmpty(filePath))
        {
            Debug.LogError("File CSV belum diset!");
            return;
        }

        int death = DeathManager.Instance.GetDeathCount();

        string line = level + "," + death + "," + w.dropID + "," + w.weaponType + "," + w.atk + "," + w.hp + "," + w.spd;

        File.AppendAllText(filePath, line + "\n");
    }
}