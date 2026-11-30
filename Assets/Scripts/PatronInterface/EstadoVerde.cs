using UnityEngine;

public class EstadoVerde : IEstadoSemaforo
{
    float timer = 0.0f;
    public void Ejecutar(SemaforoStateMachine semaforo)
    {
        timer += Time.deltaTime;
        if (timer > 15.0f) {
            //Cambiar a Naranja
            semaforo.CambiarEstado(new EstadoNaranja());
        }
    }

    public void Entrar(SemaforoStateMachine semaforo)
    {
        semaforo.SetLuces(true, false, false);
    }

    public void Salir(SemaforoStateMachine semaforo)
    {
        timer = 0.0f;
        semaforo.SetLuces(false, false, false);
    }
}