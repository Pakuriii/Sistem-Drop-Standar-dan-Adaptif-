using System.Collections.Generic;
using UnityEngine;

public static class LootGeneratorGA
{
    static string[] weaponTypes = { "Sword", "Axe", "Spear" };

    static int populationSize = 5;

    static int generations = 3;

    public static Weapon GenerateWeapon(int level)
    {
        List<Weapon> population = GeneratePopulation(level);

        for(int g = 0; g < generations; g++)
        {
            CalculateFitness(population, level);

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

        CalculateFitness(population, level);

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

            w.atk = Random.Range(5 + level * 2, 10 + level * 4);
            w.hp  = Random.Range(10 + level * 3, 20 + level * 5);
            w.spd = Random.Range(1 + level, 3 + level * 2);

            population.Add(w);
        }

        return population;
    }

    static void CalculateFitness(List<Weapon> population, int level)
    {
        foreach(Weapon w in population)
        {
            w.fitness = w.atk * 0.5f + w.hp * 0.3f + w.spd * 0.2f;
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

        if(Random.value < mutationRate)
            weapon.atk += Random.Range(-2, 3);

        if(Random.value < mutationRate)
            weapon.hp += Random.Range(-3, 4);

        if(Random.value < mutationRate)
            weapon.spd += Random.Range(-1, 2);

        weapon.atk = Mathf.Max(1, weapon.atk);
        weapon.hp  = Mathf.Max(1, weapon.hp);
        weapon.spd = Mathf.Max(1, weapon.spd);
    }
}
