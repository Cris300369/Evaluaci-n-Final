
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class RestartButton : MonoBehaviour
{
    public float gazeTime = 2f;

    private float timer = 0f;
    private Collider buttonCollider;

    void Awake()
    {
        buttonCollider = GetComponent<Collider>();
    }

    void OnEnable()
    {
        timer = 0f;
    }

    void Update()
    {
        if (GameManager.Instance == null ||
            !GameManager.Instance.IsGameOver)
        {
            timer = 0f;
            return;
        }

        Camera cam = Camera.main;

        if (cam == null || buttonCollider == null)
            return;

        Ray ray = new Ray(
            cam.transform.position,
            cam.transform.forward
        );

        if (buttonCollider.Raycast(
            ray, out RaycastHit hit, 10f))
        {
            timer += Time.unscaledDeltaTime;

            if (timer >= gazeTime)
            {
                timer = 0f;
                GameManager.Instance.RestartGame();
            }
        }
        else
        {
            timer = 0f;
        }
    }
}
