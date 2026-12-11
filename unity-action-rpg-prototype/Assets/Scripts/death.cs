using UnityEngine;

public class death : MonoBehaviour
{
    public int maxhealth = 50;
    public int currenthealth;
    public Animator animator;
    bool flag = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currenthealth = maxhealth;

    }

    // Update is called once per frame
    void Update()
    {
        if(flag = true)
        {

        }

    }

    public void onDeath()
    {
        currenthealth -= 20;
        if (currenthealth <= 0)
        {
            flag = true;
        }

    }
}
