using UnityEngine;

public class AnimControlTechnicien : MonoBehaviour
{
    Animator m_Animator;
    bool m_Done = false;

    float myTimePointing = 0f; 
    float targetDurationPointing = 0f;

    float minDurationPointing = 3f;

    public float maxDurationPointing = 6f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_Animator = gameObject.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("Time.time = " + Time.time);

        myTimePointing = Time.deltaTime;


        if(myTimePointing > targetDurationPointing)
        {
            Debug.Log("AnimControlTechnicien");

            m_Animator.SetTrigger("Designer");
            myTimePointing = 0;
            targetDurationPointing = Random.Range(minDurationPointing, maxDurationPointing);
            

        }

    }
}
