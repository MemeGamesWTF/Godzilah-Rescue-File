using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    // Static instance for the singleton
    public static GameManager Instance { get; private set; }

    public int GameID = 0;

    public GameObject GameOverScreen, GameWinScreen, InfoScreen;
    public GameObject  Information;
    public bool GameState = false;
    public BasePlayer Player;

    private ScoreObj Score;

    private List<GameObject> spawnedFaces = new List<GameObject>();
    public GameObject[] face;
    public Transform[] spawnPoints;
    public float spawnDelay = 1f;



    private List<GameObject> spawnedFacesTop = new List<GameObject>();
    public GameObject[] faceTop;
    public Transform[] spawnPointsTop;
    public float spawnDelayTop = 1f;

    private List<GameObject> spawnedFacesMonkey = new List<GameObject>();
    public GameObject[] faceMonkey;
    public Transform[] spawnPointsMonkey;
    public float spawnDelayMonkey = 1f;




    public ParticleSystem poff;
   

    public GameObject OldGame;
    public GameObject NewGame;

    public Text ScoreText;
    private int currentScore;

    public AudioSource GameOverReal;
    public AudioSource GameOverCartoon;
    public AudioSource Coin;
  //  public AudioSource Tap;
    public AudioSource UISound;

    public GameObject[] hearts;
    [HideInInspector] public int collisionCount = 0;

    [DllImport("__Internal")]
    private static extern void SendScore(int score, int game);

    // Awake is called when the script instance is being loaded
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Another instance of GameManager already exists. Destroying this instance.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // Persist across scenes
    }

    private void Start()
    {
        InfoScreen.SetActive(true);
        StartCoroutine(SpawnFacesCoroutine());
        StartCoroutine(SpawnFacesCoroutineMonkey());
        StartCoroutine(SpawnFacesCoroutineTop());

    }

    void Update()
    {
        if (!GameState)
            return;


    }


    IEnumerator SpawnFacesCoroutine()
    {
        while (true)
        {
            if (GameState)
            {
                int randomIndex = Random.Range(0, face.Length);
                GameObject randomFace = face[randomIndex];

                // Ensure there is at least one spawn point available
                if (spawnPoints.Length > 0)
                {
                    int spawnIndex = Random.Range(0, spawnPoints.Length);
                    GameObject spawnedFace = Instantiate(randomFace, spawnPoints[spawnIndex].position, Quaternion.identity);
                    spawnedFaces.Add(spawnedFace);
                }
                else
                {
                    Debug.LogWarning("No spawn points assigned!");
                }
                yield return new WaitForSeconds(spawnDelay);
            }
            else
            {
                yield return null;
            }
        }
    }

    IEnumerator SpawnFacesCoroutineMonkey()
    {
        while (true)
        {
            if (GameState)
            {
                int randomIndex = Random.Range(0, faceMonkey.Length);
                GameObject randomFace = faceMonkey[randomIndex];

                // Ensure there is at least one spawn point available
                if (spawnPoints.Length > 0)
                {
                    int spawnIndex = Random.Range(0, spawnPointsMonkey.Length);
                    GameObject spawnedFace = Instantiate(randomFace, spawnPointsMonkey[spawnIndex].position, Quaternion.identity);
                    spawnedFacesMonkey.Add(spawnedFace);
                }
                else
                {
                    Debug.LogWarning("No spawn points assigned!");
                }
                yield return new WaitForSeconds(spawnDelayMonkey);
            }
            else
            {
                yield return null;
            }
        }
    }


    IEnumerator SpawnFacesCoroutineTop()
    {
        while (true)
        {
            if (GameState)
            {
                int randomIndex = Random.Range(0, faceTop.Length);
                GameObject randomFace = faceTop[randomIndex];

                // Ensure there is at least one spawn point available
                if (spawnPointsTop.Length > 0)
                {
                    int spawnIndex = Random.Range(0, spawnPointsTop.Length);
                    GameObject spawnedFace = Instantiate(randomFace, spawnPointsTop[spawnIndex].position, Quaternion.identity);
                    spawnedFacesTop.Add(spawnedFace);
                }
                else
                {
                    Debug.LogWarning("No spawn points assigned!");
                }
                yield return new WaitForSeconds(spawnDelayTop);
            }
            else
            {
                yield return null;
            }
        }
    }

    public void PlayGame()
    {
        
        Time.timeScale = 1;
        Information.SetActive(false);
    }
    public void PauseGame()
    {

        Information.SetActive(true);
        StartCoroutine(Pause());
    }
    public void uiSound()
    {
        UISound.Play();
    }

    IEnumerator Pause()
    {
 

        // Wait for a specified duration (adjust the delay as needed)
        yield return new WaitForSeconds(0.2f);
        Time.timeScale = 0;


    }


    private void DestroyAllSpawnedFaces()
    {
        foreach (GameObject faceObj in spawnedFaces)
        {
            if (faceObj != null)
            {
                Destroy(faceObj);
            }
        }

        foreach (GameObject faceObj in spawnedFacesTop)
        {
            if (faceObj != null)
            {
                Destroy(faceObj);
            }
        }
        spawnedFaces.Clear();
        spawnedFacesTop.Clear();
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {

            //  GameManager.Instance.GameOVer();
           collisionCount++;

            if (collisionCount <= hearts.Length)
            {
               hearts[collisionCount - 1].SetActive(false); // Deactivate the heart
            }

            //  Debug.Log(GameManager.Instance.collisionCount);
            // Check if the collision count reaches 3
            if (collisionCount >= 3)
            {
                GameOVer();
               collisionCount = 0;
            };
        }
    }

    public void ResetFailedAttempts()
    {
        // Reset the failed attempts counter

        foreach (GameObject heart in hearts)
        {
            heart.SetActive(true);
        }
    }


    public void GameWin()
    {
        GameState = false;
        GameWinScreen.SetActive(true);
        Debug.Log(currentScore);
        SendScore(currentScore, 181);
    }

    public void GameOVer()
    {
        DestroyAllSpawnedFaces();
        GameState = false;
        GameOverScreen.SetActive(true);
        Debug.Log(currentScore);
        SendScore(currentScore, 181);
    }

    public void GameResetScreen()
    {
        collisionCount = 0;
        ResetFailedAttempts();
        ScoreText.text = "0";
        Score.score = 0;
        currentScore = 0;
        InfoScreen.SetActive(false);
        GameOverScreen.SetActive(false);
        GameWinScreen.SetActive(false);
        GameState = true;
        Player.Reset();
    }

    public void AddScore()
    {


        if (int.TryParse(ScoreText.text, out currentScore))
        {
            currentScore += 10;
            ScoreText.text = currentScore.ToString();
        }
        else
        {

            ScoreText.text = "0";
        }
    }


    public void AddScore(float f)
    {
        Score.score += f;
    }



    //HELPER FUNTION TO GET SPAWN POINT
    public Vector2 GetRandomPointInsideSprite(SpriteRenderer SpawnBounds)
    {
        if (SpawnBounds == null || SpawnBounds.sprite == null)
        {
            Debug.LogWarning("Invalid sprite renderer or sprite.");
            return Vector2.zero;
        }

        Bounds bounds = SpawnBounds.sprite.bounds;
        Vector2 randomPoint = new Vector2(
            Random.Range(bounds.min.x, bounds.max.x),
            Random.Range(bounds.min.y, bounds.max.y)
        );

        // Transform local point to world space
        return SpawnBounds.transform.TransformPoint(randomPoint);
    }


    public struct ScoreObj
    {
        public float score;
    }
}
