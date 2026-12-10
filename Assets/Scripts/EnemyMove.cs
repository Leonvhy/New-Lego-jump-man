using UnityEngine;
using Unity.AI;
using UnityEngine.AI;

// esures that the GameObject had a NavMesh compontnet, adding one automativally if needed.
[RequireComponent(typeof(NavMeshAgent))]

public class EnemyMove : MonoBehaviour
{
    // This creates a field where you assign the Player in the inspector
    public Transform target;

    // This stores a reference to the enemy's navigation component
    private NavMeshAgent agent;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Check that target has been assigned in the inpsector
        if (target == null)
        {
            // show a warning if no target has been assigned
            Debug.LogWarning("Assign a target to EnemyMove.", this);
            return;
        }
        // Tells the enemy to move towards the target
        
    }


    // Update is called once per frame
    void Update()
    {
        agent.SetDestination(target.position);
    }
}
