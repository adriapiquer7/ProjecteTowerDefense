using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SpawnZombieBase : MonoBehaviour
{
    [SerializeField]
    private Tilemap _tilemap;

     [SerializeField]
     private Ronda _ronda;

    [SerializeField] private ZombieScripts _prefabZombie;
    [SerializeField] private SOZombiesItems[] _zombies;
    [SerializeField] 
    private ZombieScripts _prefabZombie;
    [SerializeField] 
    private SOZombiesItems[] _zombies;

    [SerializeField] 
    private ZombieScripts[] _zombiRonda;

    private int _zombieMax;

    [SerializeField] 
    private int _zombieMax = 20;

    public int _contZombie = 0;

    public int _totalZombie;

    private float _time = 0;

    public float _tempsEntreZombies;

    private Vector3Int posicio;

    [SerializeField]
    private TextMeshProUGUI _hasGuanyat;

    [SerializeField]
    private TextMeshProUGUI _textEnemigos;
    [SerializeField]
    private TextMeshProUGUI _hasPerdut;

    private bool _partidaAcabada = false;

    void OnEnable()
    {
        FinalJardin.OnZombieLlegaFinal += GameOver;
    }

    void OnDisable()
    {
        FinalJardin.OnZombieLlegaFinal -= GameOver;
    }

    private void GameOver()
    {
        if (_partidaAcabada)
            return;

        _partidaAcabada = true;
        StopAllCoroutines();
        _hasPerdut.gameObject.SetActive(true);
        _hasPerdut.enabled = true;
        Time.timeScale = 0f;
    }


    private ZombieScripts CrearZombies()
    {
    
        _contZombie++;

        if(_zombies == null || _zombies.Length == 0)
        {
            Debug.LogWarning("No hay ScriptableObjects asignados en _zombies.");
            return null;
        }

        Vector3 transform = new Vector3(18, Random.Range(1, -4), 0);

        posicio = GetCellFromObject(transform);

        int op = Random.Range(0,_zombies.Length);
        ZombieScripts zombie = Instantiate(_prefabZombie);
        zombie.GetComponent<ZombieScripts>().Iniciar(posicio ,_zombies[op]);
        
        if (_tempsEntreZombies >= 4)
        {
            _tempsEntreZombies-=1f;
        }

        return zombie;
    }

    public Vector3Int GetCellFromObject(Vector3 target)
    {
        Vector3 worldPosition = target;
        return _tilemap.WorldToCell(worldPosition);
    }

    [SerializeField]
    private ZombieScripts z;

    private IEnumerator GenerarZombiesRutina()
    {
        while (_zombieMax > _contZombie)
        {
            z = CrearZombies();
            
            if(z != null)
            {
                LlistaZombies.Add(z);
                z.OnZombieHaMort += EnemicKO;
            }

            yield return new WaitForSeconds(_tempsEntreZombies);
        }
    }

    List<ZombieScripts> LlistaZombies = new List<ZombieScripts>();

    void Start()
    {
        _zombieMax = _ronda._maxZombie;
        _totalZombie = _ronda.TotalZombie;
        _tempsEntreZombies = _ronda.TempsEntreZombie;

        Time.timeScale = 1f;
        StartCoroutine(GenerarZombiesRutina());
        _textEnemigos.text = "Enemigos eliminados:"+ _totalZombie;
    }

    public void EnemicKO()
    {
        
        Debug.Log("Enemc Ko");
     _totalZombie--;

    _textEnemigos.text = "Enemigos eliminados:"+ _totalZombie;

    if(_totalZombie == 0)
        {
            
            _hasGuanyat.enabled = true;

        }

    if(z._vida <= 0)
        {
            z.OnZombieHaMort -= EnemicKO;
            _contZombie--;
        }
    

    }

    public void BorrarZombies()
    {    
        ZombieScripts[] zombie = FindObjectsByType<ZombieScripts>(FindObjectsSortMode.None);
        //Aqui he usado IA para poder encontrar los objetos;

        for (int i = 0; i < zombie.Length; i++)
        {
            Destroy(zombie[i].gameObject);
        }

        LlistaZombies.Clear();
    }

    public void CrearZombieGuardat(string nom, float vida, Vector3 posicio)
    {
    for (int i = 0; i < _zombies.Length; i++)
    {
        if (_zombies[i].Nom == nom)
        {
            ZombieScripts zombie = Instantiate(_prefabZombie);
            zombie.Iniciar(posicio, _zombies[i]);
            zombie._vida = vida;
            zombie.OnZombieHaMort += EnemicKO;
            LlistaZombies.Add(zombie);
        }
    }
    }

    public void RestaurarContadores(int cont, int total, float temps)
    {
        _contZombie = cont;
        _totalZombie = total;
        _tempsEntreZombies = temps;
        _textEnemigos.text = "Enemigos eliminados:" + _totalZombie;
        _hasGuanyat.enabled = (_totalZombie == 0);
    }
}
