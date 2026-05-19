using UnityEngine;

public static class LootGenerator
{
    static string[] weaponTypes = { "Sword", "Axe", "Spear" };

    public static Weapon GenerateWeapon(int level)
    {
        Weapon w = new Weapon();

        // ===== TYPE =====
        w.weaponType = weaponTypes[Random.Range(0, weaponTypes.Length)];

        // ===== PARAMETER KURVA =====
        float C = 1f;        // multiplier
        float k = 1.5f;      // tingkat kecuraman
        float maxLevel = 20f;

        // ===== EXPONENTIAL =====
        float raw = C * Mathf.Pow(level, k);
        float maxRaw = C * Mathf.Pow(maxLevel, k);

        // Normalisasi ke 0–1
        float normalized = raw / maxRaw;

        // Clamp biar nggak aneh kalau ada error input
        normalized = Mathf.Clamp01(normalized);

        // ===== RANGE ASLI =====
        int atkMin = 5 + level * 2;
        int atkMax = 10 + level * 4;

        int hpMin = 10 + level * 3;
        int hpMax = 20 + level * 5;

        int spdMin = 1 + level;
        int spdMax = 3 + level * 2;

        // ===== GENERATE =====
        float noise = Random.Range(0f, 0.15f); // variasi kecil, bukan liar

        w.atk = Mathf.RoundToInt(Mathf.Lerp(atkMin, atkMax, Mathf.Clamp01(normalized + noise)));
        w.hp  = Mathf.RoundToInt(Mathf.Lerp(hpMin, hpMax, Mathf.Clamp01(normalized + noise)));
        w.spd = Mathf.RoundToInt(Mathf.Lerp(spdMin, spdMax, Mathf.Clamp01(normalized + noise)));

        return w;
    }
}