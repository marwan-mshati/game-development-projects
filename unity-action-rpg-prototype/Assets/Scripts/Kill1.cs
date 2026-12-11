using UnityEngine;

public class kill1 : MonoBehaviour
{
    public float attackRange = 4.0f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Collider[] hitObjects = Physics.OverlapSphere(transform.position, attackRange);
            foreach (Collider collider in hitObjects)
            {
                if (collider.tag == "Enemy")
                {
                    EnemeyController enemyScript = collider.GetComponent<EnemeyController>();
                    enemyScript.onDeath();
                }
            }
        }
    }
}
