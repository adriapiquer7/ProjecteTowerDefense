using UnityEngine;

[CreateAssetMenu(fileName = "Ronda", menuName = "Scriptable Objects/Ronda")]
public class Ronda : ScriptableObject
{
    
    [SerializeField]
    private int _rondaId;
    public int RondaId => _rondaId;

    [SerializeField]
    private int _totalZombie;
    public int TotalZombie => _totalZombie;

    [SerializeField]
    private int _maxZombie;
    public int MaxZombie => _maxZombie;

    [SerializeField]
    private float _tempsEntreZombies;
    public float TempsEntreZombie => _tempsEntreZombies;
}
