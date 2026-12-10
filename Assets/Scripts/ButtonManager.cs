using UnityEngine;

public class ButtonManager : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject hudPanel;

    public static bool isGameStarted = false;

    private void Awake()
    {
        if (isGameStarted)
        {
            StartGame();
        }
    }
    public void StartGame()
    {
        GameManager.isGamePaused = false;
        startPanel.SetActive(false);
        hudPanel.SetActive(true);
        isGameStarted = true;
    }
    public void ExitGame()
    {
        
        Application.Quit();

        
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void SettingsOpenAndClose()
    {

        if (settingsPanel.activeSelf)
        {

            settingsPanel.SetActive(false);

            
            GameManager.isGamePaused = false;
            if (!isGameStarted)
            {
                startPanel.SetActive(true);
                GameManager.isGamePaused = true;
            }

        }
        else
        {
            settingsPanel.SetActive(true);
            startPanel.SetActive(false);
            GameManager.isGamePaused = true;
        }


    }

    
}
