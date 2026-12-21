using System.Collections.Generic;
using System.Reflection;
using System.Xml.Schema;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Tilemaps;

public class LiquidManager : MonoBehaviour
{
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private LiquidTileData air;
    [SerializeField] private List<LiquidTileData> tileDatas;
    private Dictionary<TileBase,LiquidTileData> dataFromTiles;
    public static LiquidManager Instance;
    void Start()
    {
        Instance = this;
        Object[] findAssets = Resources.LoadAll<LiquidTileData>("ScriptableObjects/Tiles/Liquids");
        foreach(LiquidTileData liquidTileData in findAssets)
        {
            tileDatas.Add(liquidTileData);
        }
        dataFromTiles = new Dictionary<TileBase, LiquidTileData>();
        foreach (var tileData in tileDatas)
        {
            foreach(var tile in tileData.tiles)
            {
                dataFromTiles.Add(tile,tileData);
            }
        }
    }
    public T GetTileVariable<T>(string var, Vector2 gridPosition)
    {
        TileBase tile = tilemap.GetTile(new Vector3Int((int)gridPosition.x,(int)(gridPosition.y-0.5f),0));
        Debug.Log(new Vector3Int((int)gridPosition.x,(int)(gridPosition.y-0.5f),0));
        if (tile == null)
        {
            FieldInfo field = air.GetType().GetField(var);
            return (T)field.GetValue(air);
        }
        else
        {
            FieldInfo field = dataFromTiles[tile].GetType().GetField(var);
            return (T)field.GetValue(dataFromTiles[tile]);
        }
    }
}