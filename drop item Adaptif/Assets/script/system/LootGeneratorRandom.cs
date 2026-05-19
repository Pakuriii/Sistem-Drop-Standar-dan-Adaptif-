using UnityEngine;

public static class LootGeneratorRandom
{
    static string[] weaponTypes = { "Sword", "Axe", "Spear" };

    public static Weapon GenerateWeapon(int tier)
    {
        Weapon w = new Weapon();

        w.weaponType = weaponTypes[Random.Range(0, weaponTypes.Length)];

        switch (tier)
        {
            case 1:
                w.atk = Random.Range(5, 11);
                w.hp  = Random.Range(10, 21);
                w.spd = Random.Range(1, 4);
                break;

            case 2:
                w.atk = Random.Range(11, 21);
                w.hp  = Random.Range(21, 36);
                w.spd = Random.Range(2, 6);
                break;

            case 3:
                w.atk = Random.Range(21, 36);
                w.hp  = Random.Range(36, 56);
                w.spd = Random.Range(3, 8);
                break;

            case 4:
                w.atk = Random.Range(36, 61);
                w.hp  = Random.Range(56, 81);
                w.spd = Random.Range(4, 11);
                break;
        }

        return w;
    }
}
