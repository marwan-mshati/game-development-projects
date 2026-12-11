using UnityEngine;
using UnityEngine.AI;
public class EnemeyController : MonoBehaviour
{

    public float lookRadius = 10.0f;
    Transform target;
    NavMeshAgent agent;

    public int health = 50;
    public Animator animator;
    bool flag = false;

    void Start()
    {
        target = PlayerManger.instance.player.transform;
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (!flag)
        {
            float distance = Vector3.Distance(target.position, transform.position);

            if (distance <= lookRadius)
            {
                agent.SetDestination(target.position);
            }

            if (distance <= agent.stoppingDistance)
            {

                FaceTarget();

            }
        }
        

    }

    void FaceTarget()
    {
        Vector3 direction = (target.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);


    }

    void OnDrawGizmosSelected()
    {
         Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, lookRadius);
    }

    public void onDeath()
    {
        health -= 20;
        if (health <= 0)
        {
            flag = true;
            GetComponent<Collider>().enabled = false;
            animator.SetBool("Dead",true);

            Destroy(gameObject, 4.0f);


        }

    }
}
