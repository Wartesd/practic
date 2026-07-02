using UnityEngine;
using System.Collections;

public class CarYOLOController : MonoBehaviour
{
    public float speed = 5f;
    public float backSpeed = 2.5f;
    public Transform obstacle;
    private Rigidbody rb;
    private Vector3 startPosition;
    private bool isExecutingManeuver = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        startPosition = transform.position;
    }

    void FixedUpdate()
    {
        if (isExecutingManeuver) return;

        float distance = Vector3.Distance(transform.position, obstacle.position);

        if (distance < 5f)
        {
            StartCoroutine(PerformManeuver());
        }
        else
        {
            rb.MovePosition(rb.position + transform.forward * speed * Time.fixedDeltaTime);
        }
    }

    IEnumerator PerformManeuver()
    {
        isExecutingManeuver = true;

        
        for (int i = 0; i < 40; i++)
        {
            rb.MovePosition(rb.position - transform.forward * backSpeed * Time.fixedDeltaTime);
            yield return new WaitForFixedUpdate();
        }

       
        for (int i = 0; i < 60; i++)
        {
            transform.Rotate(0, 2f, 0);
            yield return new WaitForFixedUpdate();
        }

        
        while (Vector3.Distance(transform.position, startPosition) > 0.5f)
        {
            Vector3 direction = (startPosition - transform.position).normalized;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), 0.2f);
            rb.MovePosition(rb.position + transform.forward * speed * Time.fixedDeltaTime);
            yield return new WaitForFixedUpdate();
        }

        isExecutingManeuver = false;
    }
}