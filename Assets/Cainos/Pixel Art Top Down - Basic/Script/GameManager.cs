
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Score")]
    [SerializeField] private TMP_Text scoreText;
    private int score = 0;
    private int totalCakes;

    [Header("Win")]
    [SerializeField] private GameObject winPanel;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        totalCakes = FindObjectsByType<CakeCollectible>(
            FindObjectsSortMode.None
        ).Length;

        scoreText.text = "Score: " + score;

        winPanel.SetActive(false);
    }

    public void CollectCake()
    {
        score++;

        scoreText.text = "Score: " + score;

        if (score >= totalCakes && totalCakes > 0)
        {
            winPanel.SetActive(true);
        }
    }
}
