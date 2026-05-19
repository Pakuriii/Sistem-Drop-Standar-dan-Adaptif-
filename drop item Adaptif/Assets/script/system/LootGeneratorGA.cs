using System.Collections.Generic;
using UnityEngine;

public static class LootGeneratorGA
{
    static string[] weaponTypes = { "Sword", "Axe", "Spear" };

    static int populationSize = 5;

    static int generations = 3;

    public static Weapon GenerateWeapon(int level)
    {
        //Ambil data kondisi player
        float point = MeanCalculator.Instance.CalculatePoint(level);

        List<Weapon> population = GeneratePopulation(level);

        for(int g = 0; g < generations; g++)
        {
            CalculateFitness(population, level, point);

            List<Weapon> newPopulation = new List<Weapon>();

            for(int i = 0; i < populationSize; i++)
            {
                Weapon parent1 = RouletteSelection(population);
                Weapon parent2 = RouletteSelection(population);

                Weapon child = Crossover(parent1, parent2);

                Mutation(child, level);

                newPopulation.Add(child);
            }

            population = newPopulation;
        }

        CalculateFitness(population, level, point);

        Weapon bestWeapon = GetBestWeapon(population);

        return bestWeapon;
    }

    static List<Weapon> GeneratePopulation(int level)
    {
        List<Weapon> population = new List<Weapon>();

        for(int i = 0; i < populationSize; i++)
        {
            Weapon w = new Weapon();

            w.weaponType = weaponTypes[Random.Range(0, weaponTypes.Length)];

            int minAtk = 5 + level * 2;
            int maxAtk = 10 + level * 4;

            int minHp = 10 + level * 3;
            int maxHp = 20 + level * 5;

            int minSpd = 1 + level;
            int maxSpd = 3 + level * 2;

            w.atk = Random.Range(minAtk, maxAtk);
            w.hp  = Random.Range(minHp, maxHp);
            w.spd = Random.Range(minSpd, maxSpd);

            population.Add(w);
        }

        return population;
    }

    static void CalculateFitness(List<Weapon> population, int level, float point)
    {
        float maxPoint = 10f;

        // Mengubah kondisi player menjadi faktor antara 0 dan 1
        float deathFactor = Mathf.Clamp01(point / maxPoint);

        float skillFactor = 1f - deathFactor;

        foreach (Weapon w in population)
        {
            float power =
                w.atk * 0.5f +
                w.hp  * 0.3f +
                w.spd * 0.2f;

            float standard = StandardCalculator.GetStandardPower(level);

            float offset = Mathf.Lerp(-0.3f, 0.3f, deathFactor);
            float target = standard * (1f + offset);

            float diff = Mathf.Abs(power - target);

            w.fitness = 1f / (1f + diff * 0.05f);
        }
    }
    
    static Weapon GetBestWeapon(List<Weapon> population)
    {
        Weapon best = population[0];

        foreach(Weapon w in population)
        {
            if(w.fitness > best.fitness)
            {
                best = w;
            }
        }

        return best;
    }

    static Weapon RouletteSelection(List<Weapon> population)
    {
        float totalFitness = 0f;

        foreach (Weapon w in population)
        {
            totalFitness += w.fitness;
        }

        float randomPoint = Random.Range(0, totalFitness);

        float current = 0f;

        foreach (Weapon w in population)
        {
            current += w.fitness;

            if (current >= randomPoint)
            {
                return w;
            }
        }

        return population[0];
    }

    static Weapon Crossover(Weapon parent1, Weapon parent2)
    {
        Weapon child = new Weapon();

        child.weaponType = Random.value > 0.5f ? parent1.weaponType : parent2.weaponType;

        child.atk = Random.value > 0.5f ? parent1.atk : parent2.atk;
        child.hp  = Random.value > 0.5f ? parent1.hp  : parent2.hp;
        child.spd = Random.value > 0.5f ? parent1.spd : parent2.spd;

        return child;
    }

    static void Mutation(Weapon weapon, int level)
    {
        float mutationRate = 0.1f;

        int minAtk = 5 + level * 2;
        int maxAtk = 10 + level * 4;

        int minHp = 10 + level * 3;
        int maxHp = 20 + level * 5;

        int minSpd = 1 + level;
        int maxSpd = 3 + level * 2;

        if(Random.value < mutationRate)
            weapon.atk += Random.Range(-2, 3);

        if(Random.value < mutationRate)
            weapon.hp += Random.Range(-3, 4);

        if(Random.value < mutationRate)
            weapon.spd += Random.Range(-1, 2);

        // clamp ke range
        weapon.atk = Mathf.Clamp(weapon.atk, minAtk, maxAtk);
        weapon.hp  = Mathf.Clamp(weapon.hp, minHp, maxHp);
        weapon.spd = Mathf.Clamp(weapon.spd, minSpd, maxSpd);
    }
}
