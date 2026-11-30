using UnityEngine;

public class SemaforoStateMachine : MonoBehaviour
{
    [SerializeField]
    public GameObject luzRoja, luzNaranja, luzVerde;

    IEstadoSemaforo estadoActualSemaforo;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Cambiar a Naranja
        CambiarEstado(new EstadoRojo());
    }

    // Update is called once per frame
    void Update()
    {
     if (estadoActualSemaforo != null)
        {
            estadoActualSemaforo.Ejecutar(this);
        } 
    }

    public void CambiarEstado(IEstadoSemaforo nuevoEstado)
    {
        if(estadoActualSemaforo != null)
        {
            estadoActualSemaforo.Salir(this);
        }
        estadoActualSemaforo = nuevoEstado;
        estadoActualSemaforo.Entrar(this);
    }

    public void SetLuces(bool verde, bool naranja, bool rojo)
    {
        luzRoja.SetActive(rojo);
        luzNaranja.SetActive(naranja);
        luzVerde.SetActive(verde);
    }
}
