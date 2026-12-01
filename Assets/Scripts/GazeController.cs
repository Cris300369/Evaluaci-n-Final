using UnityEngine;

public class GazeController : MonoBehaviour
{
    public float gazeTime = 2f;
    public float maxDistance = 30f;

    private Target currentTarget;
    private float timer = 0f;

    void Update()
    {
        Ray ray = new Ray(
            transform.position,
            transform.forward
        );

        RaycastHit hit;
        Target newTarget = null;

        if (Physics.Raycast(ray, out hit, maxDistance))
        {
            newTarget = hit.collider.GetComponent<Target>();
        }

        if (newTarget != currentTarget)
        {
            if (currentTarget != null)
            {
                currentTarget.StopLooking();
            }

            currentTarget = newTarget;
            timer = 0f;
        }

        if (currentTarget != null)
        {
            currentTarget.StartLooking();
            timer += Time.deltaTime;

            if (timer >= gazeTime)
            {
                currentTarget.DestroyTarget();
                currentTarget = null;
                timer = 0f;
            }
        }
    }
}