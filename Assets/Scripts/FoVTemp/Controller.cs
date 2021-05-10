using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class Controller : MonoBehaviour
{
    public GameObject directionalLight;
    public GameObject spotLight;
    public GameObject progressBarNearestThreatProximity;
    public GameObject textNearestThreatProximity;
    public GameObject PathFindingNode;

    GameObject[] allSafeZones;
    GameObject endZone;

    public GameObject gameOverText;
    public GameObject gameWinText;
    public float moveSpeed = 0;
    public float taskGenerationTime = 5f;

    Rigidbody rigidbody;
    Camera viewCamera;
    Vector3 velocity;
    Transform viewCameraTransform;
    private bool reportWritten = false;


    public GameObject GridObj;
    Grid gridScript;

    void Awake()
    {
        gridScript = GridObj.GetComponent<Grid>();
    }

    // Start is called before the first frame update
    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
        viewCamera = Camera.main;
        viewCameraTransform = viewCamera.GetComponent<Transform>();
        allSafeZones = GameObject.FindGameObjectsWithTag("SafeZone");
        endZone = GameObject.FindGameObjectWithTag("EndZone");
    }

    // Update is called once per frame
    void Update()
    {
        // Showing end game text if gameState is 2
        if (DataRepository.gameState == 2 && DataRepository.fuel <= 0)
        {
            WriteReport(false);
            gameOverText.SetActive(true);
            Time.timeScale = 0;
            return;
        }

        if (DataRepository.gameState == 2 && DataRepository.taskStatus >= 100)
        {
            WriteReport(true);
            gameWinText.SetActive(true);
            Time.timeScale = 0;
            return;
        }

        // Mode switching
        if (Input.GetKeyDown("n"))
        {
            if (DataRepository.gameMode == 1)
            {
                DataRepository.gameMode = 2;
                directionalLight.SetActive(false);
                spotLight.SetActive(true);
                progressBarNearestThreatProximity.SetActive(true);
                textNearestThreatProximity.SetActive(true);
            }
            else
            {
                DataRepository.gameMode = 1;
                directionalLight.SetActive(true);
                spotLight.SetActive(false);
                progressBarNearestThreatProximity.SetActive(false);
                textNearestThreatProximity.SetActive(false);
            }
        }

        if (Input.GetKeyDown("p"))
        {
            if (DataRepository.displayPath == 0)
            {
                DataRepository.displayPath = 1;
                DrawPathFinding();
            }
            else
            {
                DataRepository.displayPath = 0;
                ErasePathFinding();
            }
        }


        // Finding nearest safe zone proximity
        List<float> distToAllSafeZones = new List<float>();
        foreach (GameObject safeZone in allSafeZones)
        {
            distToAllSafeZones.Add(Vector3.Distance(safeZone.transform.position, transform.position));
        }
        distToAllSafeZones.Sort();
        DataRepository.proximityNearestSafeZone = 100 - distToAllSafeZones[0] * 2;

        // Finding nearest end zone proximity
        float distToEndZone = Vector3.Distance(endZone.transform.position, transform.position);
        DataRepository.proximityDestination = 100 - distToEndZone * 2;

        // Character movement main code
        Vector3 mousePos = viewCamera.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, viewCamera.transform.position.y));
        transform.LookAt(mousePos + Vector3.up * transform.position.y);
        velocity = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical")).normalized * moveSpeed;
    }

    void FixedUpdate()
    {
        // Move the player character
        rigidbody.MovePosition(rigidbody.position + velocity * Time.fixedDeltaTime);

        // Move the overhead camera along with the player character
        viewCameraTransform.position = new Vector3(gameObject.transform.position.x, viewCameraTransform.position.y, gameObject.transform.position.z);
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "SafeZone")
        {
            if (DataRepository.taskStatus < 100)
            {
                DataRepository.taskStatus += taskGenerationTime * Time.deltaTime;
            }
        }
        if (other.gameObject.tag == "EndZone")
        {

            if (DataRepository.taskStatus >= 100)
            {
                DataRepository.gameState = 2;
            }
        }
    }

    private void WriteReport(bool successfullyReachedDestination)
    {
        if (!reportWritten)
        {
            string path = Application.dataPath + "/Report.txt";

            float playerHealthReport = GetValidReportValueZero(DataRepository.playerHealth);
            float fuelReport = GetValidReportValueZero(DataRepository.fuel);
            float taskStatusReport = GetValidReportValueZero(DataRepository.taskStatus);
            string proximityNearestThreatReport = GetValidReportValueUnknown(DataRepository.proximityNearestThreat);
            string proximityNearestSafeZoneReport = GetValidReportValueUnknown(DataRepository.proximityNearestSafeZone);
            string proximityDestinationReport;
            if (successfullyReachedDestination)
            {
                proximityDestinationReport = "0";
            }
            else
            {
                proximityDestinationReport = GetValidReportValueUnknown(DataRepository.proximityDestination);
            }

            string currentModeReport;
            string currentPathFindingModeReport;
            if (DataRepository.gameMode == 1)
            {
                currentModeReport = "Day Mode";
            }
            else
            {
                currentModeReport = "Night Mode";
            }
            if (DataRepository.displayPath == 0)
            {
                currentPathFindingModeReport = "No Pathfinding";
            }
            else
            {
                currentPathFindingModeReport = "Pathfinding Used";
            }


            if (!File.Exists(path))
            {
                File.WriteAllText(path, "[Reports Collection]\n\n");
            }
            string content = "\n----------------------Report Log Date:" + System.DateTime.Now + "----------------------\n" +
                "Vehicle Health Left: " + playerHealthReport + "\n" +
                "Vehicle Fuel Left: " + fuelReport + "\n" +
                "Vehicle Task Status: " + taskStatusReport + "\n" +
                "Currently known Time mode: " + currentModeReport + "\n" +
                "Currently known Pathfinding mode: " + currentPathFindingModeReport + "\n" +
                "Last known nearest Threat distance: " + proximityNearestThreatReport + "\n" +
                "Last known nearest Safe Zone distance: " + proximityNearestSafeZoneReport + "\n" +
                "Last known nearest Destination distance: " + proximityDestinationReport + "\n"
                ;

            File.AppendAllText(path, content);
            reportWritten = true;
        }
    }


    // Draw pathfinding cubes
    private void DrawPathFinding()
    {
        foreach (Node n in gridScript.path)
        {
            Instantiate(PathFindingNode, n.worldPosition, Quaternion.identity);
        }
    }

    // Erase pathfinding cubes
    private void ErasePathFinding()
    {
        GameObject[] PathFindingNodes = GameObject.FindGameObjectsWithTag("PathFindingNode");
        foreach (GameObject PathFindingNode in PathFindingNodes)
            GameObject.Destroy(PathFindingNode);
    }

    private float GetValidReportValueZero(float reportValue)
    {
        if (reportValue < 0)
        {
            return 0.0f;
        }

        if (reportValue > 100)
        {
            return 100.0f;
        }

        return reportValue;
    }

    private string GetValidReportValueUnknown(float reportValue)
    {
        if (reportValue <= 0)
        {
            return "Unknown";
        }
        return reportValue.ToString();
    }
}
