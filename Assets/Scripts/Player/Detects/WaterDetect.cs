using UnityEngine;

public class WaterDetect : MonoBehaviour
{
    [Header("Options")]
    [Tooltip("Whether or not to clamp the Y-Velocity of this object.")]
    public bool LimitWaterDecent = true;
    public bool SplashOnEnter = true;
    public bool SplashOnExit = true;
    [Header("Water References:")]
    [SerializeField] private EffectSound audioSource;
    [SerializeField] private AudioClip waterLand;
    [SerializeField] private AudioClip waterJump;
    private Rigidbody2D rb;
    private float baseGravity;
    private float baseLinearDamp;
    private float baseAngularDamp;
    private float splashDelay = 0.2f;
    private float delayTimer;
    [SerializeField] private RaycastHit2D lastSurfaceTouched;
    [SerializeField] private LiquidTileData.Liquid currentLiquid;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        baseGravity = rb.gravityScale;
        baseLinearDamp = rb.linearDamping;
        baseAngularDamp = rb.angularDamping;
    }
    void Update()
    {
        delayTimer += Time.deltaTime;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Water") && gameObject.CompareTag("Player"))
        {
            Raycast();
            currentLiquid = LiquidManager.Instance.GetTileVariable<LiquidTileData.Liquid>("liquid",lastSurfaceTouched.point);
            if (SplashOnEnter)
            {
                SpawnSplashParticles(other.gameObject);
                audioSource.PlaySound(waterLand,1f,Random.Range(0.8f,1.2f),0,1,transform.position);
            }
            gameObject.GetComponent<PlayerStateManager>().playerData.inLiquid = true;
        }
        if(other.gameObject.CompareTag("Water") && (gameObject.CompareTag("Enemy") || gameObject.CompareTag("Projectile")))
        {
            Raycast();
            currentLiquid = LiquidManager.Instance.GetTileVariable<LiquidTileData.Liquid>("liquid",lastSurfaceTouched.point);
            if (SplashOnEnter)
            {
                SpawnSplashParticles(other.gameObject);
                audioSource.PlaySound(waterLand,0.8f,Random.Range(0.8f,1.2f),1,1,transform.position);
            }
            switch(gameObject.name)
            {
                case("Slime"):
                    //gameObject.GetComponent<ForceManager>().AddForce(0,-15f);
                    break;
            }
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        
        if(other.gameObject.CompareTag("Water"))
        {
            currentLiquid = LiquidManager.Instance.GetTileVariable<LiquidTileData.Liquid>("liquid",lastSurfaceTouched.point);
            rb.gravityScale = baseGravity*LiquidManager.Instance.GetTileVariable<float>("gravityMulti",lastSurfaceTouched.point);
            rb.linearDamping = LiquidManager.Instance.GetTileVariable<float>("linearDamping",lastSurfaceTouched.point);
            rb.angularDamping = LiquidManager.Instance.GetTileVariable<float>("angularDamping",lastSurfaceTouched.point);
            // Limit decent in water
            float yVelocityLimit = LiquidManager.Instance.GetTileVariable<float>("yVelocityLimit",lastSurfaceTouched.point);
            if(rb.linearVelocityY < yVelocityLimit && LimitWaterDecent)
            {
                rb.linearVelocityY = yVelocityLimit;
            }
            if (gameObject.CompareTag("Player"))
            {
                PlayerStateManager.Instance.playerData.liquidSpeedMulti = LiquidManager.Instance.GetTileVariable<float>("speedMulti",lastSurfaceTouched.point);
                PlayerStateManager.Instance.playerData.liquidJumpMulti = LiquidManager.Instance.GetTileVariable<float>("jumpMulti",lastSurfaceTouched.point);
            }
            if (gameObject.CompareTag("Enemy") || gameObject.CompareTag("Projectile"))
            {
                switch(gameObject.name)
                {
                    case("Slime"):
                        SlimeStateManager SlimeStateManagerRef;
                        SlimeStateManagerRef = gameObject.GetComponent<SlimeStateManager>();
                        SlimeStateManagerRef.liquidSpeedMulti = 2f;
                        SlimeStateManagerRef.liquidJumpMulti = 1f;
                        SlimeStateManagerRef.floating = true;
                        SlimeStateManagerRef.floatingType = SlimeStateManager.FloatingType.Liquid;
                        break;
                    case("Goblin"):
                        GoblinStateManager goblinStateManager;
                        goblinStateManager = gameObject.GetComponent<GoblinStateManager>();
                        goblinStateManager.liquidSpeedMulti = LiquidManager.Instance.GetTileVariable<float>("enemySpeedMulti",lastSurfaceTouched.point);
                        goblinStateManager.liquidJumpMulti = LiquidManager.Instance.GetTileVariable<float>("enemyJumpMulti",lastSurfaceTouched.point);
                        break;
                    case("Arrow"):
                        rb.linearDamping *= 2;
                        rb.angularDamping *= 2;
                        break;
                }
            }
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Water"))
        {
            Raycast();
            if (SplashOnExit)
            {
                SpawnSplashParticles(other.gameObject);
            }
            rb.gravityScale = baseGravity;
            rb.linearDamping = baseLinearDamp;
            rb.angularDamping = baseAngularDamp;
            if (gameObject.CompareTag("Player"))
            {
                if (SplashOnExit)
                {
                    audioSource.PlaySound(waterJump,1f,Random.Range(0.8f,1.2f),0,1,transform.position);
                }
                PlayerStateManager.Instance.playerData.liquidSpeedMulti = 1f;
                PlayerStateManager.Instance.playerData.liquidJumpMulti = 1f;
                gameObject.GetComponent<PlayerStateManager>().playerData.inLiquid = false;
            }
            if (gameObject.CompareTag("Enemy") || gameObject.CompareTag("Projectile"))
            {
                if (SplashOnExit)
                {
                    audioSource.PlaySound(waterJump,0.5f,Random.Range(0.8f,1.2f),1,1,transform.position);
                }
                switch(gameObject.name)
                {
                    case("Slime"):
                        SlimeStateManager SlimeStateManagerRef;
                        SlimeStateManagerRef = gameObject.GetComponent<SlimeStateManager>();
                        SlimeStateManagerRef.liquidSpeedMulti = 1f;
                        SlimeStateManagerRef.liquidJumpMulti = 1f;
                        SlimeStateManagerRef.floating = false;
                        return;
                    case("Goblin"):
                        GoblinStateManager goblinStateManager;
                        goblinStateManager = gameObject.GetComponent<GoblinStateManager>();
                        goblinStateManager.liquidSpeedMulti = 1f;
                        goblinStateManager.liquidJumpMulti = 1f;
                        return;
                    case("Arrow"):
                        break;
                }
            }
        }
    }
    private void SpawnSplashParticles(GameObject other)
    {
        if ((gameObject.CompareTag("Enemy") || gameObject.CompareTag("Projectile")) && delayTimer < splashDelay)
        {
            // Splash particle is on cooldown
            return;
        }
        ParticleSpawner ps = other.GetComponent<ParticleSpawner>();
        if(currentLiquid == LiquidTileData.Liquid.Mud)
        {
            ps.SpawnParticle("MudSplash",new Vector2(transform.position.x, Mathf.Round(lastSurfaceTouched.point.y)));
            ps.SpawnParticle("BigMudSplash",new Vector2(transform.position.x, Mathf.Round(lastSurfaceTouched.point.y)+0.6f));
        }
        else if(currentLiquid == LiquidTileData.Liquid.Water)
        {
            ps.SpawnParticle("WaterSplash",new Vector2(transform.position.x, Mathf.Round(lastSurfaceTouched.point.y)));
            ps.SpawnParticle("BigSplash",new Vector2(transform.position.x, Mathf.Round(lastSurfaceTouched.point.y)+0.6f));
        }
        delayTimer = 0;
    }
    private void Raycast()
    {
        lastSurfaceTouched = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y + 0.5f),Vector2.down,2.5f,LayerMask.GetMask("Water"));
        Debug.DrawRay(new Vector2(transform.position.x, transform.position.y + 0.5f),Vector2.down*2.5f,Color.skyBlue);
    }
}
