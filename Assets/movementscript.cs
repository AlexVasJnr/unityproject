using UnityEngine;
using System.Collections;

public class movementscript : MonoBehaviour
{
    public bool fakingLocation = false;
    public float scale = 1000f;

    // Center of map = Tenafly, NJ
    private const float lat0 = 40.9250f;
    private const float lon0 = -73.9620f;

    private float lonScale = Mathf.Cos(lat0 * Mathf.Deg2Rad);

    void Start()
    {
        if (!fakingLocation)
            StartCoroutine(GpsRoutine());
    }

    void Update()
    {
        if (fakingLocation)
        {
            float lat = lat0 + Mathf.Sin(Time.time * 0.2f) * 0.0005f;
            float lon = lon0 + Mathf.Cos(Time.time * 0.2f) * 0.0005f;
            SetLocation(lat, lon);
        }
    }

    IEnumerator GpsRoutine()
    {
        if (!Input.location.isEnabledByUser)
        {
            Debug.LogWarning("User did not enable GPS.");
            yield break;
        }

        Input.location.Start(0.5f);
        Input.compass.enabled = true;

        int maxWait = 20;
        while (Input.location.status == LocationServiceStatus.Initializing && maxWait > 0)
        {
            yield return new WaitForSeconds(1);
            maxWait--;
        }

        if (Input.location.status == LocationServiceStatus.Failed)
        {
            Debug.LogWarning("GPS failed.");
            yield break;
        }

        while (true)
        {
            var data = Input.location.lastData;
            SetLocation(data.latitude, data.longitude);
            yield return new WaitForSeconds(0.3f);
        }
    }

    void SetLocation(float lat, float lon)
    {
        float x = (lon - lon0) * lonScale * scale;
        float y = (lat - lat0) * scale;

        transform.position = new Vector2(x, y);
    }
}