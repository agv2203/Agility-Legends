using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NuevaPista", menuName = "Agility/Pista")]
public class PistaData : ScriptableObject
{
    public string nombrePista;
    public float longitudMetros;
    public List<ObstaculoInfo> obstaculos;

    [System.Serializable]
    public struct ObstaculoInfo
    {
        public int numero;
        public string tipo; // Valla, Tunel, etc.
        public Vector2 posicion;
    }
}
