using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class DataRepository
{
    // 0 = Menu screen, 1 = Gameplay screen, 2 = Report screen
    public static int gameState = 1;

    // 1 = Day mode, 2 = Night mode
    public static int gameMode = 1;

    // Display path to the destination or not. 0 = No. 1 = Yes
    public static int displayPath = 0;

    public static float playerHealth = 100.0f;
    public static float fuel = 60.0f;
    public static float taskStatus = 0.0f;
    public static float proximityNearestThreat = 0.0f;
    public static float proximityNearestSafeZone = 100.0f;  // Dummy value at start, setting actual value each frame in controller
    public static float proximityDestination = 0.0f;

    public static List<Transform> hazardsEncountered = new List<Transform>();



}
