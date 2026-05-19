using UnityEngine;

public class DeathSave : MonoBehaviour
{
    public static DeathSave Instance;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    string GetKey(int level)
    {
        return "Death Level " + level;
    }

    public void SaveDeath(int level, int deathCount)
    {
        PlayerPrefs.SetInt(GetKey(level), deathCount);
        PlayerPrefs.Save();

        Debug.Log("Save Death - Level " + level + " : " + deathCount);
    }

    public int LoadDeath(int level)
    {
        int value = PlayerPrefs.GetInt(GetKey(level), 0);

        Debug.Log("Load Death - Level " + level + " : " + value);

        return value;
    }

    public void ResetAll()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }

    public void ResetAllDeath()
    {
        // asumsi level kamu 1–20
        for (int i = 1; i <= 20; i++)
        {
            PlayerPrefs.DeleteKey(GetKey(i));
        }

        PlayerPrefs.Save();
        Debug.Log("Semua data death dihapus");
    }
}