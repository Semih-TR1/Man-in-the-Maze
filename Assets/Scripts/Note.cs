using UnityEngine;

public class Note : MonoBehaviour
{
    private InputSystem_Actions inputActions;
    private bool isPlayerInRange = false;

    private void Awake()
    {
        inputActions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
    }

    private void Update()
    {
        if (!isPlayerInRange || GameManager.IsGameOver) return;

        if (inputActions.Player.Interact.WasPressedThisFrame())
        {
            GameManager.AddNote();
            GameManager.Instance.SetInteractPrompt(false);
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            GameManager.Instance.SetInteractPrompt(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            GameManager.Instance.SetInteractPrompt(false);
        }
    }
}