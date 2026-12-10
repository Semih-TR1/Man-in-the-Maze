using UnityEngine;

public class MeleeEnemy : Enemy
{
    [Header("Melee Settings")]
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private int damage = 5;

    [SerializeField] private float attackSpeed = 3;
    protected override void Start()
    {
        base.Start();

        if (agent != null)
        {
            // Düþmanýn karakterin içine gömülmeyip saldýrý mesafesinde durmasýný saðlar
            agent.stoppingDistance = attackRange - 0.3f;
        }
    }

    protected override void Update()
    {
        // Ana sýnýftaki (Enemy) Move() metodunu çalýþtýrarak oyuncuyu takip eder
        base.Update();
        if (player == null || GameManager.isGamePaused)
        {
            agent.isStopped = true;
            return;
        }
        else
        {
            agent.isStopped = false;
        }

            attackSpeed -= Time.deltaTime;
        

        // Oyuncu ile düþman arasýndaki mesafeyi ölçer
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackRange && attackSpeed <= 0)
        {
            Attack();
            
        }
    }

    protected override void Attack()
    {
        attackSpeed = 3;
        PlayerHealthController.takeDamage(damage);
        Debug.Log("Yakýncý düþman vurdu! "+ damage + "hasar verdi.");
        // Ýleride buraya Game Over ekranýný tetikleyen kod gelecek
    }
}