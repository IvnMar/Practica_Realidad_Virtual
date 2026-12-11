using System.Collections.Generic;
using UnityEngine;

// Clase base para todo lo que se puede usar con la tecla E (puertas, interruptores, radio).
public abstract class Interactuable : MonoBehaviour
{
    public static readonly List<Interactuable> Todos = new List<Interactuable>();

    protected virtual void OnEnable() { Todos.Add(this); }
    protected virtual void OnDisable() { Todos.Remove(this); }

    // Punto desde el que se mide la distancia al jugador
    public virtual Vector3 Punto => transform.position;

    // Texto que aparece en pantalla
    public abstract string Mensaje { get; }

    public abstract void Interactuar();
}
