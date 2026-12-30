using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PlatformMover : MonoBehaviour
{
    [Header("Moving Platform Settings:")]
    [Tooltip("Higher is slower.")]
    public float moveSpeed = 0.1f;
    [Header("Moving Platform References:")]
    public GameObject Player;
    public GameObject Enemy;
    public Rigidbody2D platformRb;
    public Transform pointA;
    public Transform pointB;
    [SerializeField] private Vector2 currentSpeed;
    [SerializeField] private Vector2 nextPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
        currentSpeed = new Vector2(1,1);
        nextPos = pointB.position;
        transform.position = pointA.position;
        StartCoroutine(MoveTowardsPoint());
    }

    // Update is called once per frame
    void Update()
    {
        if(platformRb.linearVelocityX == 0 && platformRb.linearVelocityY == 0)
        {
            StartCoroutine(MoveTowardsPoint());
        }
    }
    private IEnumerator MoveTowardsPoint()
    {
        currentSpeed = new Vector2((nextPos.x - transform.position.x)/moveSpeed,(nextPos.y - transform.position.y)/moveSpeed);
        while(Vector2.Distance(transform.position,nextPos) > 0.2)
        {
            //Debug.Log(UnityEngine.Vector2.Distance(transform.position,nextPos));
            platformRb.linearVelocityX = currentSpeed.x;
            platformRb.linearVelocityY = currentSpeed.y;
            yield return null;
        }
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("GroundCheck"))
        {
            PlayerStateManager.Instance.playerData.OffsetVelocity.x = platformRb.linearVelocity.x;
        }
        if(other.gameObject.CompareTag("EnemyTrigger"))
        {
            //add enemy stuff later
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("PointA") && other.transform.position == pointA.position)
        {
            nextPos = pointB.position;
            StartCoroutine(MoveTowardsPoint());
        }
        if(other.gameObject.CompareTag("PointB") && other.transform.position == pointB.position)
        {
            nextPos = pointA.position;
            StartCoroutine(MoveTowardsPoint());
        }

       
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("GroundCheck"))
        {
            Player.transform.parent = null;
            PlayerStateManager.Instance.playerData.OffsetVelocity = new Vector2(0,0);
        }
        if(other.gameObject.CompareTag("EnemyTrigger"))
        {
            //other.gameObject.transform.parent = null;
        }
    }
}