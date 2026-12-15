using UnityEngine;

/// <summary>
/// Singleton pattern for MonoBehaviour-derived classes.
/// Ensures that only one instance of this class exists throughout the game.
/// </summary>
public class ScoreManager : MonoBehaviour
{
    private static ScoreManager _instance;
    public static ScoreManager Instance
    {
        get
        {
            if (_instance == null)
            {
                // Optionally, automatically create the singleton object in the scene if not present.
                var obj = new GameObject(typeof(ScoreManager).Name);
                _instance = obj.AddComponent<ScoreManager>();
            }
            return _instance;
        }
    }

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        _instance = this;
        InitializeSingleton();
    }

    /// <summary>
    /// Initializes the singleton instance. Place initialization logic here.
    /// </summary>
    protected void InitializeSingleton()
    {
        // Initialization code here
    }

    /// <summary>
    /// Called before the first frame update. Use this for initialization.
    /// </summary>
    void Start()
    {
        // Initialization code that needs to run after all `Awake` methods are called
    }

    /// <summary>
    /// Called once per frame. Main game logic goes here.
    /// </summary>
    void Update()
    {
        // Frame-by-frame logic here
    }

    // Add any other methods the singleton should have below
}
