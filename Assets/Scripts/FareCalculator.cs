using UnityEngine;
using UnityEngine.AI;

public class FareCalculator : MonoBehaviour
{
    public int GoldPerUnit = 1;

    public float GetDistance(Vector3 startingSpot, Vector3 destination)
    {
        NavMeshPath path = new NavMeshPath();

        if (NavMesh.CalculatePath(startingSpot, destination, NavMesh.AllAreas, path))
        {
            float distance = Vector3.Distance(startingSpot, path.corners[0]);

            for (int i = 1; i < path.corners.Length; i++)
            {
                distance += Vector3.Distance(path.corners[i - 1], path.corners[i]);
            }

            return distance;
        }
        return -1;
    }
}
