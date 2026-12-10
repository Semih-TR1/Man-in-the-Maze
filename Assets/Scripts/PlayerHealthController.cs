using TMPro;
using UnityEditor.Media;
using UnityEngine;

public class PlayerHealthController : MonoBehaviour
{
    [SerializeField] private static int health = 10;
    

    
    public static void takeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
           GameManager.TriggerGameOver();
        }
    }
    public static void SetPlayerHealth(int health_)
    {
        health = health_;
    }
    public static int GetPlayerHealth()
    {
        return health;
    }

}
