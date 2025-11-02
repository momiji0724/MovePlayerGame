using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class ChaseAgent : MonoBehaviour
{
    [SerializeField]
    private GameObject target;

    [SerializeField]
    private NavMeshAgent agent;

    [SerializeField] List<GameObject> wayPoints;

    private int currentWayPoint = 0;
    private bool isChasing = false;

    private bool finding = false;
    [SerializeField] float searchWait = 3;
    float searchDuration;
    Vector3 findingPosition;

    private void SetNextWayPoint()
    {
        currentWayPoint = (currentWayPoint + 1) % wayPoints.Count;
        agent.destination = wayPoints[currentWayPoint].transform.position;

    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")

        {
            NavMeshHit hit;
            if (agent.Raycast(other.gameObject.transform.position, out hit) == true)
            {
                finding = false;
            }
            else
            {
                finding = true;
                isChasing = true;
                findingPosition = target.transform.position;
            }
            //if (other.gameObject.tag == "Player")
            //{
            //    NavMeshHit hit;
            //    if (agent.Raycast(other.gameObject.transform.position, out hit) == true)
            //    {
            //        //Œ©‚¦‚È‚¢
            //    }
            //    else
            //    {
            //        isChasing = true;
            //    }
            //}
        }
    }

    private void OnTriggerExit(Collider other)
    {
        //if(other.gameObject.tag == "Player")
        //{
        //    isChasing = false;
        //}
    }

    private void Start()
    {
        agent.enabled = true;
        agent.destination = wayPoints[currentWayPoint].transform.position;
    }

    void Update()
    {
        if (isChasing == true)
        {
            agent.destination = findingPosition;
            if (agent.remainingDistance < 0.2f && finding == false)
            {
                searchDuration += Time.deltaTime;
                if (searchDuration > searchWait)
                {
                    isChasing = false;
                    searchDuration = 0;
                }
            }
            return;
        }

        if (agent.remainingDistance < 0.5f)
        {
            SetNextWayPoint();
        }
    }
}




