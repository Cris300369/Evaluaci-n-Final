using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;

        [Header("Referencias")]
        public GameObject gameOverPanel;
        public TargetSpawner targetSpawner;
        public GazeController gazeController;
        public RectTransform gameOverCanvas;
        public Transform restartButton;
        public RectTransform restartBackground;

        [Header("Configuracion de pantalla")]
        public float screenDistance = 2f;
        public float heightOffset = 0f;

        public bool IsGameOver { get; private set; }

        void Awake()
        {
            Instance = this;
            IsGameOver = false;
            Time.timeScale = 1f;

            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(false);
            }
        }

        void Update()
        {
            if (IsGameOver && Keyboard.current != null)
            {
                if (Keyboard.current.rKey.wasPressedThisFrame)
                {
                    RestartGame();
                }
            }
        }

        public void GameOver()
        {
            if (IsGameOver)
                return;

            IsGameOver = true;

            if (targetSpawner != null)
                targetSpawner.enabled = false;

            if (gazeController != null)
                gazeController.enabled = false;

            foreach (Target target in FindObjectsByType<Target>(
                FindObjectsSortMode.None))
            {
                Destroy(target.gameObject);
            }

            Camera cam = Camera.main;

            if (cam == null || gameOverPanel == null)
            {
                Debug.LogError("Falta la camara o GameOverScreen");
                return;
            }

            Vector3 direction = cam.transform.forward;
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.001f)
            {
                direction = Vector3.forward;
            }

            direction.Normalize();

            Transform screen = gameOverPanel.transform;

            screen.SetParent(null);
            screen.localScale = Vector3.one;

            screen.position =
                cam.transform.position +
                direction * screenDistance +
                Vector3.up * heightOffset;

            screen.rotation =
                Quaternion.LookRotation(direction, Vector3.up);

            if (gameOverCanvas != null)
            {
                gameOverCanvas.SetParent(screen, false);

                gameOverCanvas.pivot =
                    new Vector2(0.5f, 0.5f);

                gameOverCanvas.sizeDelta =
                    new Vector2(600f, 400f);

                gameOverCanvas.localPosition = Vector3.zero;
                gameOverCanvas.localRotation = Quaternion.identity;

                gameOverCanvas.localScale =
                    Vector3.one * 0.002f;

                Canvas canvas =
                    gameOverCanvas.GetComponent<Canvas>();

                if (canvas != null)
                {
                    canvas.renderMode = RenderMode.WorldSpace;
                    canvas.worldCamera = cam;
                }
            }

            gameOverPanel.SetActive(true);

            Canvas.ForceUpdateCanvases();

            // Alinear el collider con el boton visual.
            if (restartButton != null &&
                restartBackground != null)
            {
                restartButton.SetParent(screen, false);

                restartButton.position =
                    restartBackground.TransformPoint(
                        restartBackground.rect.center);

                restartButton.rotation =
                    restartBackground.rotation;

                Vector3 scale = restartBackground.lossyScale;

                restartButton.localScale = new Vector3(
                    restartBackground.rect.width * Mathf.Abs(scale.x),
                    restartBackground.rect.height * Mathf.Abs(scale.y),
                    0.05f
                );

                MeshRenderer mesh =
                    restartButton.GetComponent<MeshRenderer>();

                if (mesh != null)
                    mesh.enabled = false;

                BoxCollider collider =
                    restartButton.GetComponent<BoxCollider>();

                if (collider != null)
                {
                    collider.enabled = true;
                    collider.center = Vector3.zero;
                    collider.size = Vector3.one;
                }
            }

            Physics.SyncTransforms();

            Debug.Log("GAME OVER");
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;

            SceneManager.LoadScene(
                SceneManager.GetActiveScene().name
            );
        }
    }


