using System;
using Unity.Mathematics;
using UnityEngine;

public class PlantaBaseBehaviour : MonoBehaviour
{
    [SerializeField]
    public string _nom;

    [SerializeField]
    private float _vida;

    [SerializeField]
    private float _dany;
    [SerializeField]
    private float _velocitat;
    [SerializeField]
    private Sprite _sprite;
    [SerializeField]
    private float _forçaDispar;
    [SerializeField]
    private GameObject _prefabBala;

    private System.Collections.Generic.List<Transform> _zombies = new();
    
    private SpriteRenderer _spriteRenderer;
    private float _tempsTranscurrit;
    public static event Action<Vector3> OnDead;
    public static event Action<int> OnSolesGenerados;

    private int _soles;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Iniciar(Vector3 posicio, SOPlantaBase info)
    {
        transform.position=posicio;
        _nom=info.Nom;
        _vida = info.Vida;
        _dany=info.Dany;
        _velocitat=info.Velocitat; //cada quant dispara
        _sprite=info.Imatge;
        _spriteRenderer.sprite = _sprite;
        _forçaDispar=info.forçaDispar; //velocitat a la que surt la bola
        _prefabBala=info.Bala;
        _soles = info.Soles;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        _zombies.Add(collision.transform);
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        _zombies.Remove(collision.transform);
    }

    void Update()
    {
        _tempsTranscurrit+=Time.deltaTime;
        if (_soles > 0)
        {
            if (_tempsTranscurrit >= _velocitat)
            {
                _tempsTranscurrit = 0;
                OnSolesGenerados?.Invoke(_soles);
            }
            return;
        }
        if(_prefabBala == null)
            return;
        if (_tempsTranscurrit >= _velocitat && _zombies.Count > 0)
        {
            _tempsTranscurrit=0;
            GameObject balaInstanciada = Instantiate(_prefabBala, transform.position, quaternion.identity);
            balaInstanciada.GetComponent<Rigidbody2D>().linearVelocityX=_forçaDispar;
        }
    }

    public void HacerDano(float dany)
    {
        
       if (_vida <= 0)
        return;
        /*Hem fet servir la IA perque ens donaba problemes quan hi habien dos zombies atacant a la planta 
        d'aquesta manera evita que es torni a cridar a la corrutina del zombie*/
        _vida -= dany;

        if (_vida <= 0)
        {
            OnDead?.Invoke(transform.position);
            Destroy(gameObject);
        }

    }
    
}
