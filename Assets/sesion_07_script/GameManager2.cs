using UnityEngine;

public class GameManager2 : MonoBehaviour
{
    //TIENDA DE POCIONES
    int oro = 100;
    int hpRecuperado = 0;
    int pocionesCompradas = 0;
    bool seguirComprando = true;
    void Start()
    {
        while (seguirComprando == true && oro >= 15) ;
        {
            Debug.Log("oro actual: " + oro);
            Debug.Log("1 = pocion minion");
            Debug.Log("2 = pocion Dragon curativo");
            int opcion = 1;
            if (opcion == 1)
            {
                if (oro >= 15)
                {
                    oro = oro - 15;
                hpRecuperado = 20;
                    pocionesCompradas++;

                    Debug.Log("Compraste una pocion minion");
                }
         
            }
            if (opcion == 2) 
            {
                if (oro >= 30) 
                {
                    oro = oro - 30; 
                    hpRecuperado = 50;
                    pocionesCompradas++;

                    Debug.Log("Compraste una pocion Dragon curativo");

                    Debug.Log("pociones compradas:" + pocionesCompradas);
                    Debug.Log("HP recuperado: " + hpRecuperado);
                    Debug.Log("Oro restante:" + oro);

                }

            }

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
