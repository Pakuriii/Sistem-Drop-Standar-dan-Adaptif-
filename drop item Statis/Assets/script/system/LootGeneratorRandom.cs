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
                w.atk = Random.Range(7, 30);
                w.hp  = Random.Range(13, 45);
                w.spd = Random.Range(2, 13);
                break;

            case 2:
                w.atk = Random.Range(12, 50);
                w.hp  = Random.Range(28, 70);
                w.spd = Random.Range(7, 13);
                break;

            case 3:
                w.atk = Random.Range(27, 70);
                w.hp  = Random.Range(43, 95);
                w.spd = Random.Range(12, 33);
                break;

            case 4:
                w.atk = Random.Range(37, 90);
                w.hp  = Random.Range(58, 120);
                w.spd = Random.Range(17, 43);
                break;
        }

        return w;
    }
}
