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
        Instance = this;
    }

    void Start()
    {
        level = 1;
        Debug.Log("Level awal: " + level);
        LoadLevel();
        UpdateUI();
    }

    public void SetLevel(int newLevel)
    {
        level = Mathf.Clamp(newLevel, 1, 20);
        SaveLevel();
        UpdateUI();
    }

    public void LevelUp()
    {
        if (level < MAX_LEVEL)
        {
            level++;
            Debug.Log("Level : " + level);
            SaveLevel();
            UpdateUI();
        }
    }

    public void LevelDown()
    {
        if (level > MIN_LEVEL)
        {
            level--;
            Debug.Log("Level : " + level);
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

        
        tierText.text  = "Tier : " + tier;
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
}
