using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraShake01 : MonoBehaviour
{
    public static CameraShake01 instance;
    private Vector3 originalPos;
   
    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        originalPos = transform.position;
    }

    public void Shake(float duration, float strength)
    {
        StartCoroutine(ShakeRoutine(duration, strength));
        
    }


    IEnumerator ShakeRoutine(float duration, float strength)
    {
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float offsetX = Random.Range(-1f, 1f) * strength;
            float offsetY = Random.Range(-1f, 1f) * strength;
            transform.position = originalPos + new Vector3(offsetX, offsetY, 0);
            yield return null;
        }
        transform.position = originalPos;
    }


   
}
