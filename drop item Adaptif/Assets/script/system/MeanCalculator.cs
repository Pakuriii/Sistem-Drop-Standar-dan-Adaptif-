using UnityEngine;

public class MeanCalculator : MonoBehaviour
{
    public static MeanCalculator Instance;

    void Awake()
    {
        Instance = this;
    }

    public float CalculatePoint(int targetLevel)
    {
        float point = 0f;

        for (int i = 1; i <= targetLevel; i++)
        {
            int death = DeathSave.Instance.LoadDeath(i);

            if (i == 1)
            {
                point = death;
            }
            else
            {
                point = (point + death)/ 2f;
            }
        }

        Debug.Log("Point Level " + targetLevel + " = " + point);

        return point;
    }
}