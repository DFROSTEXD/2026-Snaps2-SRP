using UnityEngine;

[RequireComponent(typeof(Light))]
public class LightFlicker : MonoBehaviour
{
    public float minIntensity = 0.0f;
    public float maxIntensity = 2.0f;

    public float minDelay = 0.05f;
    public float maxDelay = 0.3f;

    private Light pointLight;
    private float timer;

    void Start()
    {
        pointLight = GetComponent<Light>();
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            pointLight.intensity = Random.Range(
                minIntensity, maxIntensity);

            timer = Random.Range(minDelay, maxDelay);
        }
    }
}
