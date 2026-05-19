using UnityEngine;

public static class StandardCalculator
{
    public static float GetStandardPower(int level)
    {
        // RANGE ATK
        int atkMin = 5 + level * 2;
        int atkMax = 10 + level * 4;

        // RANGE HP
        int hpMin = 10 + level * 3;
        int hpMax = 20 + level * 5;

        // RANGE SPD
        int spdMin = 1 + level;
        int spdMax = 3 + level * 2;

        // ambil nilai tengah (quality = 0.5)
        float atk = Mathf.Lerp(atkMin, atkMax, 0.5f);
        float hp  = Mathf.Lerp(hpMin, hpMax, 0.5f);
        float spd = Mathf.Lerp(spdMin, spdMax, 0.5f);

        // hitung power
        float power =
            atk * 0.5f +
            hp  * 0.3f +
            spd * 0.2f;

        return power;
    }
}