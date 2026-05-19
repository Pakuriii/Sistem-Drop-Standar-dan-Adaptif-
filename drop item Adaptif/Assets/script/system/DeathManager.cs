using UnityEngine;
using TMPro;

public class DeathManager : MonoBehaviour
{
    public static DeathManager Instance;

    public TextMeshProUGUI deathText;

    private int deathCount = 0;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        DeathSave.Instance.ResetAllDeath();
        int level = LevelManager.Instance.GetCurrentLevel();
        deathCount = DeathSave.Instance.LoadDeath(level);
        UpdateUI();
    }

    public void DeathUp()
    {
        deathCount++;

        int level = LevelManager.Instance.GetCurrentLevel();
        DeathSave.Instance.SaveDeath(level, deathCount);

        Debug.Log("Death sekarang: " + deathCount);

        UpdateUI();
    }

    public void DeathDown()
    {
        if (deathCount > 0)
        {
            deathCount--;

            int level = LevelManager.Instance.GetCurrentLevel();
            DeathSave.Instance.SaveDeath(level, deathCount);

            UpdateUI();
        }
    }

    public void SetDeath(int value)
    {
        deathCount = Mathf.Max(0, value);
        UpdateUI();
    }

    public int GetDeathCount()
    {
        return deathCount;
    }

    void UpdateUI()
    {
        if (deathText != null)
            deathText.text = "Mati : " + deathCount;
    }
}