
using UnityEngine;

public class Target : MonoBehaviour
{
    [Header("Modelo del asteroide")]
    public Transform asteroidModel;

    [Header("Materiales")]
    public Material normalMaterial;
    public Material selectedMaterial;

    [Header("Tiempo de vida")]
    public float lifeTime = 10f;

    [Header("Rotacion")]
    public float rotationSpeed = 20f;

    private float remainingTime;
    private Renderer[] targetRenderers;
    private Material[][] originalMaterials;
    private bool eliminated = false;
    private Vector3 originalScale;

    void Awake()
    {
        if (asteroidModel != null)
        {
            targetRenderers =
                asteroidModel.GetComponentsInChildren<Renderer>();
        }
        else
        {
            targetRenderers = GetComponents<Renderer>();
        }

        originalMaterials = new Material[targetRenderers.Length][];

        for (int i = 0; i < targetRenderers.Length; i++)
        {
            originalMaterials[i] =
                targetRenderers[i].sharedMaterials;
        }

        remainingTime = lifeTime;
        originalScale = transform.localScale;

        StopLooking();
    }

    void Update()
    {
        if (eliminated)
            return;

        if (GameManager.Instance != null &&
            GameManager.Instance.IsGameOver)
            return;

        // Rotacion del asteroide.
        if (asteroidModel != null)
        {
            asteroidModel.Rotate(
                new Vector3(0.5f, 1f, 0.3f) *
                rotationSpeed * Time.deltaTime
            );
        }

        // Tiempo restante.
        remainingTime -= Time.deltaTime;

        float percentage = Mathf.Clamp01(
            remainingTime / lifeTime
        );

        // Reducir el tamaño con el tiempo.
        transform.localScale = originalScale *
            Mathf.Lerp(0.5f, 1f, percentage);

        // Perder si se acaba el tiempo.
        if (remainingTime <= 0f)
        {
            eliminated = true;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.GameOver();
            }

            Destroy(gameObject);
        }
    }

    public void StartLooking()
    {
        if (selectedMaterial == null)
            return;

        foreach (Renderer renderer in targetRenderers)
        {
            Material[] materials = renderer.sharedMaterials;

            for (int i = 0; i < materials.Length; i++)
            {
                materials[i] = selectedMaterial;
            }

            renderer.sharedMaterials = materials;
        }
    }

    public void StopLooking()
    {
        for (int i = 0; i < targetRenderers.Length; i++)
        {
            if (normalMaterial != null)
            {
                Material[] materials = originalMaterials[i];

                Material[] replacement =
                    new Material[materials.Length];

                for (int j = 0; j < replacement.Length; j++)
                {
                    replacement[j] = normalMaterial;
                }

                targetRenderers[i].sharedMaterials = replacement;
            }
            else
            {
                targetRenderers[i].sharedMaterials =
                    originalMaterials[i];
            }
        }
    }

    public void DestroyTarget()
    {
        if (eliminated)
            return;

        if (GameManager.Instance != null &&
            GameManager.Instance.IsGameOver)
            return;

        eliminated = true;

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddPoint();
        }

        Destroy(gameObject);
    }
}
