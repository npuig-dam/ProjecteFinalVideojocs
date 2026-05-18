using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityStandardAssets.Characters.FirstPerson;

public class Enemy : MonoBehaviour
{
    public Transform player;
    private NavMeshAgent navMeshAgent;
    public FirstPersonController plController;

    // Start is called once before the first execution of Update after the MonoBehaviour is create

    private void Awake()
    {

    }
    void Start()
    {

        navMeshAgent = GetComponent<NavMeshAgent>();
        plController = FindObjectOfType<FirstPersonController>();

        NavMeshHit hit;
        if (NavMesh.SamplePosition(transform.position, out hit, 3.0f, NavMesh.AllAreas))
        {
            navMeshAgent.Warp(hit.position);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (plController == null)
        {
            plController = FindObjectOfType<FirstPersonController>();
            return; 
        }

        if (plController != null)
        {
            navMeshAgent.SetDestination(plController.transform.position);
        }
    }



    private void OnTriggerEnter(Collider other)
    {
       
        if (other.CompareTag("Player"))
        {
 
            string Actual = SceneManager.GetActiveScene().name;

    
            SceneManager.LoadScene(Actual);
        }
    }
}
