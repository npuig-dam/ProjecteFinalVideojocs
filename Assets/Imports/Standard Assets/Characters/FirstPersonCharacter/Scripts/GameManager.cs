using UnityEngine;

public class GameManager : MonoBehaviour
{
    void Update()
    {
      
        int objetosRestantes = GameObject.FindGameObjectsWithTag("Item").Length;

    
        if (objetosRestantes == 0)
        {
            GanarPartida();
        }
    }

    void GanarPartida()
    {
        Debug.Log("You won");

        Enemy elEnemigo = FindObjectOfType<Enemy>();

    
        if (elEnemigo != null)
        {
            Destroy(elEnemigo.gameObject);
            Debug.Log("mort");
        }
    }
}
