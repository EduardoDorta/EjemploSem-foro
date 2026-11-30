//la clase base de los estados
//Todos los estados tendrán lo que dice aquí
//Es una plantilla de los estados

using System;
using System.Runtime.CompilerServices;

public interface IEstadoSemaforo
{
    void Entrar(SemaforoStateMachine semaforo);
    void Ejecutar(SemaforoStateMachine semaforo);
    void Salir(SemaforoStateMachine semaforo);

}