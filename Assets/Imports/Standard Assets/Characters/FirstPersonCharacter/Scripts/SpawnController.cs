using UnityEngine;

public class SpawnController : MonoBehaviour
{
  
    [SerializeField] private GameObject enemyPrefab;

   
    [SerializeField] private Transform[] spawnPoints;

    void Start()
    {
        SpawnRandom();
    }

    void SpawnRandom()
    {
   

 
        int indiceAleatorio = Random.Range(0, spawnPoints.Length);
        Transform puntoElegido = spawnPoints[indiceAleatorio];

 
        Instantiate(enemyPrefab, puntoElegido.position, puntoElegido.rotation);
    }
}
