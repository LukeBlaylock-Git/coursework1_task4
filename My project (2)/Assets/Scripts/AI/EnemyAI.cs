using System.IO;
using System.Threading;
using UnityEngine;
using UnityEngine.AI;
public class EnemyAI : MonoBehaviour
{
    
    public enum State { Patrol, Chase } 
    public State currentState; 
    public NavMeshAgent agent; 
    public Transform playerTarget; 
    [Header("Patrol Settings")]
    public Transform[] waypoints; 
    private int currentWaypointIndex = 0; 
    public float idle = 0f; 
    public float lostPlayerDelay = 2f;
    public float lostPlayerTimer = 0f;
    [Header("Detection")]
    public float detectionRange = 10f; 
    [Range(0, 360)]
    public float viewAngle = 90f; 
 
    public LayerMask obstacleMask; 
    public LayerMask playerMask; 
    void Start()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if (waypoints.Length > 0) 
        {
            agent.SetDestination(waypoints[0].position);
        }
    }
    void Update()
    {
       
        switch (currentState)
        {
            case State.Patrol:
                Patrol(); 
                Scan();  
                break;

            case State.Chase: 
                Chase();
                ScanForTarget(); 
                break;

        }
    }

    void Chase()
    {

        if (playerTarget != null)
        {
            agent.SetDestination(playerTarget.position);
        }
    }
    void Patrol()
    {
        if (waypoints.Length == 0) return; 

     
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
           
            idle += Time.deltaTime; 

            if (idle > 2f)
            {
                currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
                agent.SetDestination(waypoints[currentWaypointIndex].position);
                idle = 0f;
            }
        }
    }


    void Scan()
    {
        if (PlayerFound())
        {
            currentState = State.Chase;
        }
    }
    void ScanForTarget()
    {
        float distance = Vector3.Distance(transform.position, playerTarget.position);


        if (distance > detectionRange && !PlayerFound()) 
        {
            lostPlayerTimer += Time.deltaTime;
            if (lostPlayerTimer >= lostPlayerDelay) 
            {
                currentState = State.Patrol;
                lostPlayerTimer = 0f;
                agent.SetDestination(waypoints[currentWaypointIndex].position);
            }
        }
        else
        {
            lostPlayerTimer = 0f; 
        }
    }
        bool PlayerFound()
    {
        if (playerTarget == null) return false;
   
        Vector3 DirToPlayer = (playerTarget.position - transform.position);
        float DstToPlayer = DirToPlayer.magnitude;
        if (DstToPlayer < detectionRange)
        {
           
            
        if (Vector3.Angle(transform.forward, DirToPlayer) < viewAngle / 2)
            {   if (!Physics.Raycast(transform.position, DirToPlayer, DstToPlayer, obstacleMask))
                {
                    return true; 
                }
            }
        }
        return false; 
    }
    public void GuardReset() //Custom tool call
    {
        currentState = State.Patrol;
        lostPlayerTimer = 0f;
        idle = 0f; 

        currentWaypointIndex = 0;

        if(waypoints.Length > 0)
        {
            transform.position = waypoints[0].position;
            agent.SetDestination(waypoints[0].position);
        }
    }
}