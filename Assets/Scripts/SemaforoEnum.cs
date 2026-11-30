using UnityEngine;

public class SemaforoEnum : MonoBehaviour
{
    public enum EstadoEnumSemaforo
    {
        enRojo,
        enVerde,
        enNaranja
    }
    [SerializeField]
    EstadoEnumSemaforo estadoSemaforo = EstadoEnumSemaforo.enRojo;

    float timer = 0f;

    [SerializeField]
    GameObject luzRoja, luzVerde, luzNaranja;

    private void Start()
    {
        //Poner Luces Rojo
        SetLuces(false, false, true);
  
    }

    void SetLuces (bool verde, bool naranja, bool rojo)
    {
        //Asignamos las variables booleanas con los gameobject
        luzVerde.SetActive(verde);
        luzNaranja.SetActive(naranja);
        luzRoja.SetActive(rojo);
    }
    void Update()
    {
        timer += Time.deltaTime;
        switch (estadoSemaforo)
        {
            //Revisa en que estado está el semáforo y si es el correcto ejecuta la accion y luego con el (break) se va del switch
            case EstadoEnumSemaforo.enRojo:
                EjecutarSemaforoRojo();
                break;
            case EstadoEnumSemaforo.enVerde:
                EjecutarSemaforoVerde();
                break;
            case EstadoEnumSemaforo.enNaranja:
                EjecutarSemaforoNaranja();
                break;
        }
        void EjecutarSemaforoRojo()
        {
            if (timer > 10.0f)
            {
                //Poner Luz en verde
                estadoSemaforo = EstadoEnumSemaforo.enVerde;
                SetLuces(true, false, false);
                timer = 0.0f;
            }
        }
        void EjecutarSemaforoVerde()
        {
            if (timer > 15.0f)
            {
                //Poner luz en Naranja
                estadoSemaforo = EstadoEnumSemaforo.enNaranja;
                SetLuces(false,true,false);
                timer = 0.0f;
            }
        }
        void EjecutarSemaforoNaranja()
        {
            if (timer > 2.0f)
            {
                //Poner luz en rojo
                estadoSemaforo = EstadoEnumSemaforo.enRojo;
                SetLuces(false, false, true);
                timer = 0.0f;
            }
        }
    }
}
