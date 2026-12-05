using UnityEngine;
using System.Collections;

public class IfStatements : MonoBehaviour
{
    float coffeeTemperture = 85.0f;
    float hotLimitTemperature = 70.0f;
    float coldLimitTemperature = 40.0f;


    void Update ()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            TemperatureTest();

        coffeeTemperture -= Time.deltaTime * 5f;
    }

    void TemperatureTest ()
    {
        // if the coffes temperature is greater than the hottestes drinking
        if(coffeeTemperture > hotLimitTemperature)
        {
            // ... do this.
            print("Coffee is too hot.");
        }
        // if it isnt,but the coffee temperature is coldest
        else if(coffeeTemperture < coldLimitTemperature)
        {
            // ... do tthis.
            print("Coffee is too cold.");

        }
        // if it is neither of those then
        else
        {
            // ... do this.
            print("Coffee is just right.");
        }
    }
}
