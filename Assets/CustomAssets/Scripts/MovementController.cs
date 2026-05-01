using UnityEngine;
using UnityEngine.AI;

public class MovementController : MonoBehaviour
{
    [SerializeField] private GameObject target;
    private NavMeshAgent meshAgent;

    void Start()
    {
        target = GameObject.FindGameObjectWithTag("MainCamera");
        meshAgent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        meshAgent.SetDestination(target.transform.position);
        // I'm sorry professor. It was really dumb of me not to put this in update. I apologize. lol
    }
}
