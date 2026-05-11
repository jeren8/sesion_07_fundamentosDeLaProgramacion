using UnityEngine;

public class GameManager : MonoBehaviour
{
    int nivel = 1;
    int xp = 0;
    int xpGanada = 30;
    void Start()
    {
        while (nivel < 5)
        {
            xp = xp + xpGanada;
            Debug.Log("Experiencia actual: " + xp);
            if (xp >= 100) 
            {
                nivel = nivel + 1;
                xp = 0;
                Debug.Log("subiste de nivel " +  nivel + "!");

            }
        }
        Debug.Log("Llegaste al nivel 5 , !Eres un crack¡");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
