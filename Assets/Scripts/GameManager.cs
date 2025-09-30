using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    Intro,
    Playing,
    Dead
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameState State = GameState.Intro;

    public float playStartTime;
    public int lives = 3;
    
    [Header("References")]
    [SerializeField] private GameObject introUI;
    [SerializeField] private GameObject deadUI;
    [SerializeField] private GameObject enemySpawner;
    [SerializeField] private GameObject foodSpawner;
    [SerializeField] private GameObject goldenSpawner;
    [SerializeField] private Player playerScript;
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Audio")]
    [SerializeField] private AudioClip bgmIntro;
    [SerializeField] private AudioClip bgmPlaying;
    [SerializeField] private AudioClip bgmDead;
    
    private AudioSource audioSource;
    private GameState lastState; // 직전 상태 저장
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        audioSource.loop = true; // BGM은 반복 재생
    }
    
    void Start()
    {
        introUI.SetActive(true);
        ChangeBGM(bgmIntro);
    }

    float CalculateScore()
    {
        return Time.time - playStartTime;
    }

    void SaveHighScore()
    {
        int score = Mathf.FloorToInt(CalculateScore());
        int currentHighScore = PlayerPrefs.GetInt("highScore");
        if (score > currentHighScore)
        {
            PlayerPrefs.SetInt("highScore", score);
            PlayerPrefs.Save();
        }
    }

    int GetHighScore()
    {
        return PlayerPrefs.GetInt("highScore");
    }

    public float CalculateGameSpeed()
    {
        if (State != GameState.Playing)
        {
            return 5f;
        }
        float speed = 8f + (0.5f * Mathf.Floor(CalculateScore() / 10f));
        return Mathf.Min(speed, 30f);
    }
    
    void Update()
    {
        // 상태가 바뀔 때만 BGM 변경
        if (lastState != State)
        {
            switch (State)
            {
                case GameState.Intro:
                    ChangeBGM(bgmIntro);
                    break;
                case GameState.Playing:
                    ChangeBGM(bgmPlaying);
                    break;
                case GameState.Dead:
                    ChangeBGM(bgmDead);
                    break;
            }
            lastState = State;
        }
        
        if (State == GameState.Playing)
        {
            scoreText.text = "Score: " + Mathf.FloorToInt(CalculateScore());
        }
        else if (State == GameState.Dead)
        {
            scoreText.text = "High Score: " + GetHighScore();
        }
        
        if (State == GameState.Intro && Input.GetKeyDown(KeyCode.Space))
        {
            State = GameState.Playing;
            introUI.SetActive(false);
            enemySpawner.SetActive(true);
            foodSpawner.SetActive(true);
            goldenSpawner.SetActive(true);
            playStartTime = Time.time;
        }

        if (State == GameState.Playing && lives == 0)
        {
            playerScript.KillPlayer();
            enemySpawner.SetActive(false);
            foodSpawner.SetActive(false);
            goldenSpawner.SetActive(false);
            deadUI.SetActive(true);
            State = GameState.Dead;
            SaveHighScore();
        }

        if (State == GameState.Dead && Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene("main");
        }
    }
    
    private void ChangeBGM(AudioClip clip)
    {
        if (audioSource.clip == clip) return; // 같은 음악이면 변경하지 않음
        audioSource.clip = clip;
        audioSource.Play();
    }
}
