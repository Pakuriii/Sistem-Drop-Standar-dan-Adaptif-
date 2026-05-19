using UnityEngine;

public class SimulasiWeapon : MonoBehaviour
{
    public int maxLevel = 20;
    public int dataPerLevel = 10;

    void Simulate(int deathValue, string fileName)
    {
        DataLogger.Instance.SetFileName(fileName);

        for (int level = 1; level <= maxLevel; level++)
        {
            // Set level dulu
            LevelManager.Instance.SetLevel(level);


            // Set death ke sistem
            DeathManager.Instance.SetDeath(deathValue);
            DeathSave.Instance.SaveDeath(level, deathValue);

            // Generate weapon beberapa kali
            for (int i = 0; i < dataPerLevel; i++)
            {
                LootManager.Instance.CreateAndStoreWeapon();
            }
        }
    }

    public void SetProPlayer()
    {
        Simulate(0, "pro_player");
        Debug.Log("JAGO");
    }

    public void SetNormalPlayer()
    {
        Simulate(5, "normal_player");
        Debug.Log("STANDAR");
    }

    public void SetNoobPlayer()
    {
        Simulate(10, "noob_player");
        Debug.Log("NOOB");
    }

    public void SetRandomPlayer()
    {
        DataLogger.Instance.SetFileName("random_player");

        for (int level = 1; level <= maxLevel; level++)
        {
            int value = Random.Range(0, 11);

            LevelManager.Instance.SetLevel(level);

            DeathManager.Instance.SetDeath(value);
            DeathSave.Instance.SaveDeath(level, value);

            for (int i = 0; i < dataPerLevel; i++)
            {
                LootManager.Instance.CreateAndStoreWeapon();
            }
        }

        Debug.Log("RANDOM");
    }

    public void SetProgressiveDownPlayer()
    {
        DataLogger.Instance.SetFileName("progressive_Down_player");

        for (int level = 1; level <= maxLevel; level++)
        {
            int value = Mathf.Max(0, 10 - level / 2);

            LevelManager.Instance.SetLevel(level);

            DeathManager.Instance.SetDeath(value);
            DeathSave.Instance.SaveDeath(level, value);

            for (int i = 0; i < dataPerLevel; i++)
            {
                LootManager.Instance.CreateAndStoreWeapon();
            }
        }

        Debug.Log("PROGRESIF DOWN");
    }

    public void SetProgressiveUpPlayer()
    {
        DataLogger.Instance.SetFileName("progressive_Up_player");

        for (int level = 1; level <= maxLevel; level++)
        {
            int value = Mathf.Min(10, level / 2);

            LevelManager.Instance.SetLevel(level);

            DeathManager.Instance.SetDeath(value);
            DeathSave.Instance.SaveDeath(level, value);

            for (int i = 0; i < dataPerLevel; i++)
            {
                LootManager.Instance.CreateAndStoreWeapon();
            }
        }

        Debug.Log("PROGRESIF UP");
    }
}