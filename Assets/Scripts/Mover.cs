using UnityEngine;
using UnityEngine.AI;

public class Mover : MonoBehaviour
{
    public NavMeshAgent agent;
    public GameObject obj;

    private void Start()
    {
        GetDistance();
    }

    private void GetDistance()
    {

        NavMeshPath path = new NavMeshPath();

        if (NavMesh.CalculatePath(agent.transform.position, obj.transform.position, agent.areaMask, path))
        {
            float distance = Vector3.Distance(agent.transform.position, path.corners[0]);

            for (int i = 1; i < path.corners.Length; i++)
            {
                distance += Vector3.Distance(path.corners[i - 1], path.corners[i]);
            }
        }   
    }
}
