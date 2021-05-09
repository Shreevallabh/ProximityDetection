using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{

    public GameObject progressBarDestinationProximity;
    public GameObject progressBarSafeZoneProximity;
    public GameObject progressBarNearestThreatProximity;
    public GameObject progressBarFuel;
    public GameObject progressBarHealth;
    public GameObject progressBarTask;

    Image progressBarDestinationProximityImage;
    Image progressBarSafeZoneProximityImage;
    Image progressBarNearestThreatProximityImage;
    Image progressBarFuelImage;
    Image progressBarHealthImage;
    Image progressBarTaskImage;


    // Start is called before the first frame update
    void Start()
    {
        progressBarDestinationProximityImage = progressBarDestinationProximity.GetComponent<Image>();
        progressBarSafeZoneProximityImage = progressBarSafeZoneProximity.GetComponent<Image>();
        progressBarNearestThreatProximityImage = progressBarNearestThreatProximity.GetComponent<Image>();
        progressBarFuelImage = progressBarFuel.GetComponent<Image>();
        progressBarHealthImage = progressBarHealth.GetComponent<Image>();
        progressBarTaskImage = progressBarTask.GetComponent<Image>();

        // Setting initial values for UI elements
        progressBarDestinationProximityImage.fillAmount = DataRepository.proximityDestination / 100;
        progressBarSafeZoneProximityImage.fillAmount = DataRepository.proximityNearestSafeZone / 100;
        progressBarNearestThreatProximityImage.fillAmount = DataRepository.proximityNearestThreat / 100;
        progressBarFuelImage.fillAmount = DataRepository.fuel / 100;
        progressBarHealthImage.fillAmount = DataRepository.playerHealth / 100;
        progressBarTaskImage.fillAmount = DataRepository.taskStatus / 100;
    }

    // Update is called once per frame
    void Update()
    {
        // Reduce the fuel by one every one second.
        if (DataRepository.fuel > 0)
        {
            DataRepository.fuel = DataRepository.fuel - Time.deltaTime;
        }
        else
        {
            DataRepository.gameState = 2;
        }


        // Keep UI elements updated every frame
        progressBarDestinationProximityImage.fillAmount = DataRepository.proximityDestination / 100;
        progressBarSafeZoneProximityImage.fillAmount = DataRepository.proximityNearestSafeZone / 100;
        progressBarNearestThreatProximityImage.fillAmount = DataRepository.proximityNearestThreat / 100;
        progressBarFuelImage.fillAmount = DataRepository.fuel / 100;
        progressBarHealthImage.fillAmount = DataRepository.playerHealth / 100;
        progressBarTaskImage.fillAmount = DataRepository.taskStatus / 100;

    }
}
