using System.IO;
using UnityEngine;

public class DataLogger : MonoBehaviour
{
    public static DataLogger Instance;

    private string filePath;

    void Awake()
    {
        Instance = this;

        filePath = Application.persistentDataPath + "/standard_player.csv";

        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath, "Level,Death,DropID,WeaponType,ATK,HP,SPD\n");
        }
    }

    public void LogWeapon(int level, Weapon w)
    {
        string line = level + ",0," + w.dropID + "," + w.weaponType + "," + w.atk + "," + w.hp + "," + w.spd;

        File.AppendAllText(filePath, line + "\n");

        Debug.Log("CSV Saved: " + line);
    }
}