using UnityEngine;
using System.Collections;
using UnityEngine.Audio;

public class Sawblade : MonoBehaviour
{
    [Header("Sawblade Settings:")]
    [SerializeField] private float activeDistance = 10f;
    [SerializeField] private float upDistance = 1f;
    [Tooltip("Time it takes for the sawblade to make it from one side to the other.")]
    [SerializeField] private float sawbladeTime = 1;
    [Tooltip("How long it takes for the sawblade to go up/down.")]
    [SerializeField] private float upTime = 0.334f;
    public enum LeftRight
    {
        Left,
        Right,
    }
    public LeftRight SawbladeDirection;
    [SerializeField] private bool playerDetected;
    [Header("Sawblade References:")]
    [SerializeField] private GameObject sprite;
    [SerializeField] private GameObject DetectPlayerLeft;
    [SerializeField] private GameObject DetectPlayerRight;
    [SerializeField] private GameObject SawbladeHitbox;
    [SerializeField] private Rigidbody2D sawbladeRb;
    [SerializeField] private AudioSource SawbladeAudioSource;
    [SerializeField] private float SawbladeSpinVolume;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Reset();
        sawbladeRb = GetComponent<Rigidbody2D>();
    }
    public void Reset()
    {
        gameObject.SetActive(true);
        transform.localPosition = new Vector3(0,0);
        // Depending on the sawblades dircection its set to, it will set the opposite player detector to false
        DetectPlayerLeft.SetActive(true);
        DetectPlayerRight.SetActive(true);
        if (SawbladeDirection == LeftRight.Right)
        {
            DetectPlayerLeft.SetActive(false);
        }
        if (SawbladeDirection == LeftRight.Left)
        {
            DetectPlayerRight.SetActive(false);
        }
        playerDetected = false;
    }

    // Update is called once per frame
    void Update()
    {
        sprite.transform.Rotate(0,0,5f * ((SawbladeDirection == LeftRight.Right) ? -1f : 1f));
        // Sets the sounds volume to the audio sources volume
        if(SawbladeSpinVolume > 1)
        {
            SawbladeSpinVolume = 1;
        }
        SawbladeAudioSource.volume = SawbladeSpinVolume;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        // If the player isnt already detected and the player goes into the player detector trigger, it will set the player detects to false, play the sawblade cutting sound on loop, and start a coroutine
        if ((other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("Enemy")) && (!playerDetected))
        {
            DetectPlayerLeft.SetActive(false);
            DetectPlayerRight.SetActive(false);
            SawbladeAudioSource.Play();
            //StartCoroutine(Move());
            StartCoroutine(SawbladeUp());
        }

    }
    private IEnumerator SawbladeUp()
    {
        float startingY = transform.localPosition.y;
        // SawbladeSpinVolume is for fading in and out the volume over time
        float elapsed = 0;
        bool moving = false;
        SawbladeSpinVolume = 0f;
        while (upDistance > transform.localPosition.y)
        {
            elapsed += Time.deltaTime;
            SawbladeSpinVolume += upDistance/upTime * Time.deltaTime;
            transform.localPosition = new Vector2(transform.localPosition.x, upDistance/upTime * elapsed + startingY);
            //Debug.Log("UpTime: " + upTime + " UpDist: " + upDistance + " Elapsed: " + elapsed + " StartingY: " + startingY + " Combined: " + (upDistance/upTime * elapsed + startingY));
            if(transform.localPosition.y >= upDistance / 2 && !moving)
            {
                moving = true;
                StartCoroutine(Move());
            }
            yield return null;
        }
        playerDetected = true;
    }
    private IEnumerator Move()
    {
        float startX = transform.localPosition.x;
        float elapsed = 0;
        while(elapsed < sawbladeTime - upTime/2)
        {
            elapsed += Time.deltaTime;
            transform.localPosition = new Vector2(activeDistance/sawbladeTime * ((SawbladeDirection == LeftRight.Right) ? 1f : -1f)* elapsed + startX,transform.localPosition.y);
            yield return null;
        }
        StartCoroutine(SawbladeDown());
        while(elapsed < sawbladeTime)
        {
            elapsed += Time.deltaTime;
            transform.localPosition = new Vector2(activeDistance/sawbladeTime * ((SawbladeDirection == LeftRight.Right) ? 1f : -1f)* elapsed + startX,transform.localPosition.y);
            yield return null;
        }
        
    }
    public IEnumerator SawbladeDown()
    {
        Debug.Log("Starting Down");
        float startingY = transform.localPosition.y;
        float elapsed = 0;
        while (0 < transform.localPosition.y)
        {
            elapsed += Time.deltaTime;
            SawbladeSpinVolume -= upDistance/upTime * Time.deltaTime;
            transform.localPosition = new Vector2(transform.localPosition.x, -1 * upDistance/upTime * elapsed + startingY);
            //Debug.Log("UpTime: " + upTime + " UpDist: " + upDistance + " Elapsed: " + elapsed + " StartingY: " + startingY + " Combined: " + (-1*upDistance/upTime * elapsed + startingY));
            yield return null;
        }
        gameObject.SetActive(false);
    }
}