using System;
using System.IO;
using UnityEngine;

public class SaveLoadJuego : MonoBehaviour
{
    [SerializeField] 
    private SpawnPlantaBase _spawnPlantas;

    [SerializeField] 
    private SpawnZombieBase _spawnZombies;
 
    private string SaveFile = "partida.json";
 
    [Serializable]
    public struct SaveData
    {
        public int diners;
 
        public string[] plantaNoms;

        public Vector3[] plantaPosicions;
 
        public string[] zombieNoms;

        public float[] zombieVides;

        public Vector3[] zombiePosicions;
 
        public int contZombie;

        public int totalZombie;
        
        public float tempsEntreZombies;
 
        public SaveData(int diner, PlantaBaseBehaviour[] plantas, ZombieScripts[] zombies,
                        int contZombies, int totalZombies, float temps)
        {
            diners = diner;
 
            int lenP = plantas.Length;
            plantaNoms = new string[lenP];
            plantaPosicions = new Vector3[lenP];
            for (int i = 0; i < lenP; i++)
            {
                plantaNoms[i] = plantas[i]._nom;
                plantaPosicions[i] = plantas[i].transform.position;
            }
 
            int lenZ = zombies.Length;
            zombieNoms = new string[lenZ];
            zombieVides = new float[lenZ];
            zombiePosicions = new Vector3[lenZ];
            for (int i = 0; i < lenZ; i++)
            {
                zombieNoms[i] = zombies[i]._nom;
                zombieVides[i] = zombies[i]._vida;
                zombiePosicions[i] = zombies[i].transform.position;
            }
 
            contZombie = contZombies;
            totalZombie = totalZombies;
            tempsEntreZombies = temps;
        }
    }
 
    private string ToJson()
    {

        PlantaBaseBehaviour[] plantas = FindObjectsByType<PlantaBaseBehaviour>(FindObjectsSortMode.None);
        ZombieScripts[] zombies = FindObjectsByType<ZombieScripts>(FindObjectsSortMode.None);
        //Para encontrar los objetos, lo he buscado con IA
 
        SaveData data = new SaveData(_spawnPlantas._money, plantas, zombies,
            _spawnZombies._contZombie, _spawnZombies._totalZombie, _spawnZombies._tempsEntreZombies);
 
        return JsonUtility.ToJson(data, true);
    }
 
    private void FromJson(string json)
    {
        SaveData data = JsonUtility.FromJson<SaveData>(json);
 
        _spawnPlantas.SetMoney(data.diners);
 
        _spawnPlantas.BorrarPlantas();
        for (int i = 0; i < data.plantaNoms.Length; i++)
        {
            _spawnPlantas.CrearPlantaGuardada(data.plantaNoms[i], data.plantaPosicions[i]);
        }
 
        _spawnZombies.BorrarZombies();
        for (int i = 0; i < data.zombieNoms.Length; i++)
        {
            _spawnZombies.CrearZombieGuardat(data.zombieNoms[i], data.zombieVides[i], data.zombiePosicions[i]);
        }
 
        _spawnZombies.RestaurarContadores(data.contZombie, data.totalZombie, data.tempsEntreZombies);
    }
 
    public void Save()
    {
        string filepath = GetFilePath();
 
        try
        {
            File.WriteAllText(filepath, ToJson());
        }
        catch (Exception e)
        {
            Debug.LogError($"Error: No se ha pogut crear: {filepath} . Per el motiu de : {e.Message}");
        }
    }
 
    public void Load()
    {
        string filepath = GetFilePath();
 
        try
        {
            FromJson(File.ReadAllText(filepath));
        }
        catch (Exception e)
        {
            Debug.LogError($"Error: No se ha pogut carregar: {filepath}. Per el motiu de : S{e.Message}");
        }
    }
 
    private string GetFilePath()
    {
        return Path.Combine(Application.persistentDataPath, SaveFile);
    }
}
 

