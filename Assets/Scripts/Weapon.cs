using System.Collections;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [Header("Weapon Settings")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private int damage = 1;
    [SerializeField] private float fireRate = 0.35f; // Ardýþýk iki atýþ arasý bekleme süresi
    [SerializeField] private float range = 50f;

    [Header("Simple Recoil")]
    [SerializeField] private float recoilDistance = 0.08f;
    [SerializeField] private float recoilRecoverySpeed = 12f;

    private InputSystem_Actions inputActions;
    private float nextFireTime = 0f;
    private Vector3 initialLocalPosition;

    [SerializeField]private GameObject muzzleLight;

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

    private void Start()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        initialLocalPosition = transform.localPosition;
    }

    private void Update()
    {

        // Silah geri teptiyse yumuþakça eski pozisyonuna dönsün
        transform.localPosition = Vector3.Lerp(transform.localPosition, initialLocalPosition, Time.deltaTime * recoilRecoverySpeed);

        if (GameManager.IsGameOver|| GameManager.isGamePaused) return;

        // Sol týk (Attack) basýldýðýnda ve bekleme süresi dolduðunda ateþ et
        if (inputActions.Player.Attack.WasPressedThisFrame() && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Shoot();
        }
    }

    private void Shoot()
    {
        // Silahý görsel olarak hafifçe geriye it (geri tepme hissi)
        transform.localPosition = initialLocalPosition - Vector3.forward * recoilDistance;
        StartCoroutine(FlashMuzzle());

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            // Çarpýlan objede veya üst objesinde Enemy bileþeni varsa hasar ver
            Enemy targetEnemy = hit.collider.GetComponentInParent<Enemy>();
            if (targetEnemy != null)
            {
                targetEnemy.TakeDamage(damage);
            }
        }
    }

    private IEnumerator FlashMuzzle()
    {
        muzzleLight.SetActive(true);
        yield return new WaitForSeconds(0.05f);
        muzzleLight.SetActive(false);
    }
}