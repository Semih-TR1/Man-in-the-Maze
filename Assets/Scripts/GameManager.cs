using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public static bool IsGameOver = false;
    public static int CollectedNotes = 0;
    public static int TotalNotes = 8;

    public static bool isGamePaused;

    
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI interactPromptText;
    [SerializeField] private GameObject gameOverUI;
    [SerializeField] private TextMeshProUGUI winText;


    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip ambianceClip;

    
    [SerializeField] private TextMeshProUGUI noteText;
    [SerializeField] private TextMeshProUGUI hpText;

    private void Awake()
    {
        Instance = this;
        IsGameOver = false;
        CollectedNotes = 0;
        isGamePaused = true;

        audioSource.clip = ambianceClip;
        audioSource.Play();
    }

    private void Start()
    {
        SetInteractPrompt(false);
    }

    private void Update()
    {
        if (PlayerHealthController.GetPlayerHealth() < 0)
        {
            hpText.text = "HP: 0";
            return;
        }
        noteText.text = $" {CollectedNotes}/{TotalNotes}";
        
        
        hpText.text = "HP: " + PlayerHealthController.GetPlayerHealth();
    }
    public static void AddNote()
    {
        CollectedNotes++;

        
        Debug.Log($"Toplanan Not: {CollectedNotes}/{TotalNotes}");




        if (CollectedNotes < TotalNotes)
        {
            // Henüz 8 not olmadýysa sýradaki notu rastgele bir noktada oluþtur
            if (NoteSpawner.Instance != null)
            {
                NoteSpawner.Instance.SpawnNextNote();
            }
        }
        else
        {
            Instance.winText.gameObject.SetActive(true);
            Debug.Log("Tüm notlar toplandý! Oyunu Kazandýn!");
            // Ýleride buraya kazanma ekraný veya çýkýþ kapýsý açýlma kodu gelecek
        }
    }

    public void SetInteractPrompt(bool isVisible)
    {
        if (interactPromptText != null)
        {
            interactPromptText.gameObject.SetActive(isVisible);
        }
    }

    public static void TriggerGameOver()
    {
        if (IsGameOver) return;

        isGamePaused = true;
        IsGameOver = true;

        if (Instance != null)
        {
            Instance.SetInteractPrompt(false);
            if (Instance.gameOverUI != null) Instance.gameOverUI.SetActive(true);
        }


        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        // Aktif olan mevcut sahneyi baþtan yükler
        
        PlayerHealthController.SetPlayerHealth(10);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        
        
    }
}