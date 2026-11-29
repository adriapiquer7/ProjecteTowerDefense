using System;
using UnityEngine;

public class FinalJardin : MonoBehaviour
{
    public static event Action OnZombieLlegaFinal;

    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Trigger con: " + collision.name);
        if (collision.GetComponent<ZombieScripts>() != null)
            OnZombieLlegaFinal?.Invoke();
    }
}
