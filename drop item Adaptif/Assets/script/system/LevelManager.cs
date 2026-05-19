using UnityEngine;
using TMPro;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    public TextMeshProUGUI levelText;
    public TextMeshProUGUI tierText;

    private int level = 1;
    private const int MAX_LEVEL = 20;
    private const int MIN_LEVEL = 1;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        DataLogger.Instance.SetFileName("gameplay");
        DeathSave.Instance.ResetAllDeath();
        
        LoadLevel();
        UpdateUI();
    }

    public void LevelUp()
    {
        if (level < MAX_LEVEL)
        {
            // save death level lama
            DeathSave.Instance.SaveDeath(level, DeathManager.Instance.GetDeathCount());

            level++;

            // load death level baru
            int newDeath = DeathSave.Instance.LoadDeath(level);
            DeathManager.Instance.SetDeath(newDeath);

            SaveLevel();
            UpdateUI();
        }
    }

    public void LevelDown()
    {
        if (level > MIN_LEVEL)
        {
            DeathSave.Instance.SaveDeath(level, DeathManager.Instance.GetDeathCount());

            level--;

            int newDeath = DeathSave.Instance.LoadDeath(level);
            DeathManager.Instance.SetDeath(newDeath);

            SaveLevel();
            UpdateUI();
        }
    }

    public int GetCurrentLevel()
    {
        return level;
    }

    void UpdateUI()
    {
        levelText.text = "Level : " + level;

        int tier = TierManager.Instance.GetTierByLevel(level);
        tierText.text = "Tier : " + tier;
    }

    void SaveLevel()
    {
        PlayerPrefs.SetInt("PlayerLevel", level);
        PlayerPrefs.Save();
    }

    void LoadLevel()
    {
        level = PlayerPrefs.GetInt("PlayerLevel", 1);
    }

    public void SetLevel(int newLevel)
    {
        // save death dari level lama
        DeathSave.Instance.SaveDeath(level, DeathManager.Instance.GetDeathCount());

        level = Mathf.Clamp(newLevel, MIN_LEVEL, MAX_LEVEL);

        // load death level baru
        int newDeath = DeathSave.Instance.LoadDeath(level);
        DeathManager.Instance.SetDeath(newDeath);

        SaveLevel();
        UpdateUI();
    }
}