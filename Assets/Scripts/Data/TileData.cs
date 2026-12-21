using Mono.Cecil.Cil;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "TileData", menuName = "ScriptableObjects/TileData")]
public class TileData : ScriptableObject
{
    public TileBase[] tiles;
    public AudioClip land;
    public AudioClip jump;
}