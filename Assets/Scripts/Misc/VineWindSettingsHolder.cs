using UnityEngine;

public class VineWindSettingsHolder : MonoBehaviour
{
    /// <summary>
    /// The only reason this script exists is so I can Multi-Edit the wind speeds of groups of vines.
    /// </summary>
    [Header("Wind")]
    public float windStrength = 100;
    public float windVariance = 25;
    public float windSpeed = 1;
}