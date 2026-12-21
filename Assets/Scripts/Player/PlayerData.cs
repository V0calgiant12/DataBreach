using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "ScriptableObjects/PlayerData")]
public class PlayerData : ScriptableObject
{
    [Header("General Stats")]
    public int playerHealth = 5;
    public int maxHealth = 5;
    public float fastFallCounter = 0;
    public float jumpBufferCounter = 0;
    public float coyoteTimeCounter = 0;
    public float sprintBufferCounter = 0;
    public float interactingCooldown = 0;
    public float iFrames = 0;
    public float bufferedAtk = 0;
    public int ricochet = 0;
    public Vector2 lastCheckpoint = new Vector2(0,0);
    public Vector2 bufferedAtkDir = new Vector2(0,0);
    public Vector2 knockbackReduction = new Vector2(1,1);
    [Header("Movement")]
    public float basePlayerSpeed;
    public float playerSpeed;
    public float generalSpeedMulti = 1;
    public float liquidSpeedMulti = 1;
    public float liquidJumpMulti = 1;
    public bool sprinting = false;
    public bool crouching = false;
    public bool doubleJumpAvailable = true;
    public bool movementAllowed = true;
    public bool limitedMovement = false;
    public bool shortJumping = true;
    public bool autoResetSpeed = true;
    [Header("Checks")]
    public bool leftOrRight = false;
    public bool interacting = false;
    public bool inAirGust = false;
    public bool pickUpHeart = false;
    public bool playerDead = false;
    public bool resetVelocity = false;
    public bool inLiquid = false;
    public bool hasHeartCoin = false;
    public bool heartCoinSaved = false;
    public bool invincible = false;
    [Header("References")]
    public Rigidbody2D PlayerRb;
    public Vector2 OffsetVelocity;
    public Animator anim;
}