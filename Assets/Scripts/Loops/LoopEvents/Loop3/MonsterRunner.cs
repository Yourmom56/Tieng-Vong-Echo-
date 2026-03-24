using UnityEngine;
using System.Collections;

public class MonsterRunner : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;

    public float speed = 8f;

    public Animator animator;

    bool running = false;

    public void Run()
    {
        if (running) return;

        StartCoroutine(RunRoutine());
    }

    IEnumerator RunRoutine()
    {
        running = true;

        transform.position = pointA.position;
        transform.rotation = pointA.rotation;

        animator.SetTrigger("Run");

        while (Vector3.Distance(transform.position, pointB.position) > 0.1f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                pointB.position,
                speed * Time.deltaTime
            );

            yield return null;
        }

        gameObject.SetActive(false);
    }
}