using System.Collections;
using UnityEngine;

public class MenuSound : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private bool audioEnabled;
    private float timer;
    void OnEnable()
    {
        audioEnabled = false;
        StartCoroutine(TimerUpdate());
    }
    private IEnumerator TimerUpdate()
    {
        timer = 0;
        while(timer < 0.1f)
        {
            timer += Time.unscaledDeltaTime;
            yield return null;
        }
        audioEnabled = true;
    }
    public void PlaySound(AudioClip audio)
    {
        if(audioEnabled)
        {
            GameObject audioClone = Instantiate(prefab);
            audioClone.GetComponent<MenuAudioSource>().MenuSound(audio,1);
        }
    }
}