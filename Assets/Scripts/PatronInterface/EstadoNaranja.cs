using UnityEngine;

public class EstadoNaranja : IEstadoSemaforo
{
    float timer = 0.0f;
    public void Ejecutar(SemaforoStateMachine semaforo)
    {
        timer += Time.deltaTime;
        if (timer > 2.0f){
            //Cambiar a Rojo
            semaforo.CambiarEstado(new EstadoRojo());
        }
    }

    public void Entrar(SemaforoStateMachine semaforo)
    {
        semaforo.SetLuces(false, true, false);
    }

    public void Salir(SemaforoStateMachine semaforo)
    {
        timer= 0.0f;
        semaforo.SetLuces(false, false, false);
    }
}
