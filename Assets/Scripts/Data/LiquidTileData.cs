using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "LiquidTileData", menuName = "ScriptableObjects/LiquidTileData")]
public class LiquidTileData : TileData
{
    public enum Liquid
    {
        Air,
        Water,
        Mud
    }
    public Liquid liquid;
    public float gravityMulti;
    public float linearDamping;
    public float angularDamping;
    public float speedMulti;
    public float jumpMulti;
    public float enemySpeedMulti;
    public float enemyJumpMulti;
    [Tooltip("The value to clamp the Y-Velocity to.")]
    public float yVelocityLimit;
}