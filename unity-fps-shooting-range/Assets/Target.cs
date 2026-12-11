using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.AI;


public class Target : MonoBehaviour
{
    public float lookRadius = 200.0f;
    Transform target;
    NavMeshAgent agent;

    public Animator animator;
    public float health = 100f;



    void Start()
    {
        target = PlayerManger.instance.player.transform;
        agent = GetComponent<NavMeshAgent>();
    }


    void Update()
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
    public void TakeDamage(float amount)
    {
        health-=amount;
        if (health <= 0f) {
            StartCoroutine(Die());        
        }
    }

    IEnumerator Die()
    {
        animator.SetBool("isAlive", true);
        Rigidbody rb = GetComponent<Rigidbody>();
        CharacterController cc = GetComponent<CharacterController>();

        if (rb != null)
        {
            Destroy(rb);
        }
        if (cc != null)
        {
            Destroy(cc);
        }

        yield return new WaitForSeconds(3f);

        SceneManager.LoadScene("GameOver");
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Destroy(gameObject);
    }

}
