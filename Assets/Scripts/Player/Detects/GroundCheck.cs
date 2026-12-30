using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    [Header("Ground Check References:")]
    
    public bool _IsGrounded;
    public bool _IsStone;
    public bool _IsWood;
    public bool _IsLeaves;
    public bool _IsComputer;
    public bool _InCutscene = false;
    [SerializeField] private bool activelyColliding = false;
    public static GroundCheck Instance;
    private PlayerStateManager playerStateManager;
    [SerializeField] private Rigidbody2D rb;
    private string[] groundTags = {"Ground","Stone","Wood","MovingPlatform","Leaves","ComputerTile"};

    void Start()
    {
        Instance = this;
        playerStateManager = transform.parent.GetComponent<PlayerStateManager>();
    }
    void Update()
    {
        activelyColliding = false;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_InCutscene && other.gameObject.CompareTag("Ground") && GeneralCutsceneManager.Instance.cutscene == GeneralCutsceneManager.CutsceneType.Intro)
        {
            TriggerShake.Instance.BurstShake(15,1,true,0);
            UpdateVariables(other);
        }
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        if(rb.linearVelocityY < 0.1f || other.gameObject.CompareTag("MovingPlatform"))
        {
            activelyColliding = true;
            //Debug.Log("Stay " + other.gameObject.CompareTag("Ground"));
            UpdateVariables(other);
        }
        else
        {
            UpdateVariables(other);
            _IsGrounded = false;
        }
    }
    private void OnTriggerExit2D(Collider2D other) 
    {
        if (!activelyColliding && other.isTrigger == false && MultiTagCheck.CompareTags(other.gameObject,groundTags))
        {
            _IsGrounded = false;
        }
        if (other.gameObject.CompareTag("Stone"))
        {
            _IsStone = false;
        }
        if (other.gameObject.CompareTag("Wood"))
        {
            _IsWood = false;
        }
        if (other.gameObject.CompareTag("Leaves"))
        {
            _IsLeaves = false;
        }
        if (other.gameObject.CompareTag("ComputerTile"))
        {
            _IsComputer = false;
        }
    }
    private void UpdateVariables(Collider2D other)
    {
        GroundTypeCheck(other);
        if (other.isTrigger == false && MultiTagCheck.CompareTags(other.gameObject,groundTags))
        {
            _IsGrounded = true;
        }
        else
        {
            _IsGrounded = false;
        }
        if (!_InCutscene)
        {
            playerStateManager.UpdateSounds();
        }
    }
    private void GroundTypeCheck(Collider2D other)
    {
        if (other.gameObject.CompareTag("Stone"))
        {
            _IsStone = true;
            return;
        }
        if (other.gameObject.CompareTag("Wood"))
        {
            _IsWood = true;
            return;
        }
        if (other.gameObject.CompareTag("Leaves"))
        {
            _IsLeaves = true;
            return;
        }
        if (other.gameObject.CompareTag("ComputerTile"))
        {
            _IsComputer = true;
            return;
        }
    }
}