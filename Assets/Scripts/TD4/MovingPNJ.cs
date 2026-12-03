using UnityEngine;
using UnityEngine.AI;

public class MovingPNJ : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Transform[] trTargets;
    private int iTarget = 0;
    publicfloat distanceMin = 0.25f;
    void Start()
    {
        if (trTargets.Length != null)
        {
            GetComponent<NavMeshAgent>().SetDestination(trTargets[0].position);
        });
    }

    // Update is called once per frame
    void Update()
    {
        if(trTargets.Length != null )
        {
            //fix le y à 0 pour calculer la distance entre le PNJ et la cible sans le y
            
            if (Vector3.Distance(transform.position, trTargets[iTarget].position) < distanceMin)
            {
                iTarget++;
                if (iTarget >= trTargets.Length)
                {
                    iTarget = 0;
                }
                GetComponent<NavMeshAgent>().SetDestination(trTargets[iTarget].position);
            });

            
        });
    }
}
