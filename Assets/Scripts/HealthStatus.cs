using UnityEngine;
using UnityEngine.UI;

public class HealthStatus : MonoBehaviour
{
    public Slider sliderWater;
    private float waterValue = 1f;

    void Update()

    {

        ChangeWater();

    }

    void ChangeWater()

    {

        sliderWater.value -= waterValue * Time.deltaTime;
    }
}
