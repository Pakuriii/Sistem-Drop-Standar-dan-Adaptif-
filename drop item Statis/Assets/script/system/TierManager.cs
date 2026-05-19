using UnityEngine;

public class TierManager : MonoBehaviour
{
    public static TierManager Instance;

    void Awake()
    {
        Instance = this;
    }

    public int GetTierByLevel(int level)
    {
        if (level <= 5) return 1;
        else if (level <= 10) return 2;
        else if (level <= 15) return 3;
        else return 4;
    }
}
