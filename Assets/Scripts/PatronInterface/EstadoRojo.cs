using UnityEngine;

public class EstadoRojo : IEstadoSemaforo
{
    float timer = 0.0f;
    public void Ejecutar(SemaforoStateMachine semaforo)
    {
        Debug.Log("Esta en rojo");
        timer += Time.deltaTime;
        if (timer > 10.0f)
        {
            //Cambiar a verde
            semaforo.CambiarEstado(new EstadoVerde());
        }
    }

    public void Entrar(SemaforoStateMachine semaforo)
    {
        semaforo.SetLuces(false, false, true);
    }

    public void Salir(SemaforoStateMachine semaforo)
    {
        timer = 0.0f;
        semaforo.SetLuces(false, false, false);
    }
}
