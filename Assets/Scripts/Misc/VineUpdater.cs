using UnityEngine;

public class VineUpdater : MonoBehaviour
{
    public GameObject LinkedObjectTop;
    public GameObject LinkedObjectBottom;
    [Tooltip("The file path to the texture used for the vines. Must have 3 parts to the texture.")]
    public string texturePath = "Objects/Vines";
    public int sectionCount;
    public float updateOffset;
    public float windStrength = 100;
    public float windVariance = 25;
    public float windSpeed = 1;
    public float windOffset;
    [SerializeField] private float windAcceleration; // Velocity from the wind. A holder for the math.
    [SerializeField] private float windMult; // Another holder for math;
    private float timer;
    private Rigidbody2D rb;
    void OnEnable()
    {
        rb = GetComponent<Rigidbody2D>();
        timer = windOffset;
        CancelInvoke("OffsetUpdate");
        InvokeRepeating("OffsetUpdate", updateOffset + (sectionCount != 0 ? sectionCount/100 : 0),0.05f);
    }
    void OffsetUpdate()
    {
        if (LinkedObjectBottom == null)
        {
            GetComponent<SpriteRenderer>().sprite = Resources.LoadAll<Sprite>(texturePath)[sectionCount == 0 ? 3:2];
        }
        if(LinkedObjectTop == null)
        {
            GetComponent<EnemyHit>().DamageEnemy(1,0,0,0);
        }
    }
    void Update()
    {
        timer += Time.deltaTime;
        float finalStrength = windStrength + Mathf.Sin(timer)*windVariance;
        windMult = finalStrength * ((sectionCount + 1f)/2f);
        windAcceleration = (Mathf.Sin(timer * windSpeed) * windMult) - (windMult/2);
        rb.AddForceX(windAcceleration*Time.deltaTime);
    }
}