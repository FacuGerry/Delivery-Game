using UnityEngine;

public class ServiceProvider : MonoBehaviour
{
    public static ServiceProvider Instance;

    public InputManager InputManager { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        StartServices();
    }

    private void StartServices()
    {
        InputManager = gameObject.AddComponent<InputManager>();
    }
}