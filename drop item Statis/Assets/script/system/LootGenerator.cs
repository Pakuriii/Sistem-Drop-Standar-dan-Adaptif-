using UnityEngine;

public static class LootGenerator
{
    static string[] weaponTypes = { "Sword", "Axe", "Spear" };

    // simpan quality sebelumnya (biar smooth antar level)
    static float lastQuality = 0.45f;

    public static Weapon GenerateWeapon(int level)
    {
        Weapon w = new Weapon();

        // ===== TYPE =====
        w.weaponType = weaponTypes[Random.Range(0, weaponTypes.Length)];

        // ===== RANGE BERDASARKAN LEVEL =====
        int atkMin = 5 + level * 2;
        int atkMax = 10 + level * 4;

        int hpMin = 10 + level * 3;
        int hpMax = 20 + level * 5;

        int spdMin = 1 + level;
        int spdMax = 3 + level * 2;

        // ===== BASE QUALITY (TENGAH) =====
        float baseQuality = 0.5f;

        // ===== RANDOM KECIL (BIAR NGGAK LIAR) =====
        float randomOffset = Random.Range(-0.1f, 0.1f);

        float targetQuality = Mathf.Clamp01(baseQuality + randomOffset);

        // ===== SMOOTHING (ANTI ZIG-ZAG) =====
        float smoothFactor = 0.4f; // makin kecil = makin halus
        float quality = Mathf.Lerp(lastQuality, targetQuality, smoothFactor);

        lastQuality = quality;

        // ===== GENERATE STAT =====
        w.atk = Mathf.RoundToInt(Mathf.Lerp(atkMin, atkMax, quality));
        w.hp  = Mathf.RoundToInt(Mathf.Lerp(hpMin, hpMax, quality));
        w.spd = Mathf.RoundToInt(Mathf.Lerp(spdMin, spdMax, quality));

        return w;
    }
}