using UnityEngine;

public class ButterflyMover : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 0.25f;
    private int current = 0;

    void Update()
    {
        if (waypoints.Length == 0) return;

        Transform target = waypoints[current];
        Vector3 direction = target.position - transform.position;

        // Bewegung zum Ziel
        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        // Drehung in Bewegungsrichtung
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
        }

        // Nächster Wegpunkt?
        if (Vector3.Distance(transform.position, target.position) < 0.1f)
        {
            current = (current + 1) % waypoints.Length;
        }
    }
}