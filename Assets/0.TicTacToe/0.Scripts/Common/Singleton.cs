using UnityEngine;
using UnityEngine.SceneManagement;

public abstract class Singleton<T> : MonoBehaviour where T : Component
{
    protected static T _instance;

    public static T Instance
    {
        // each time Instance is called
        get
        {
            // if instance exists, returns instance
            if (_instance == null)
            {
                // if instance does not exist, tries to find one
                _instance = FindFirstObjectByType<T>();
                if (_instance == null)
                {
                    // if nothing is found, creates new instance
                    GameObject obj = new();
                    obj.name = typeof(T).Name;
                    _instance = obj.AddComponent<T>();
                }
            }
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this as T;
            DontDestroyOnLoad(gameObject);

            // adds a new method to call when a scene loads
            SceneManager.sceneLoaded += OnSceneLoad;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    protected abstract void OnSceneLoad(Scene scene, LoadSceneMode mode);
}
