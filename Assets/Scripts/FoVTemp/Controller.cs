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
            //WriteReport();
            gameOverText.SetActive(true);
            Time.timeScale = 0;
            return;
        }

        if (DataRepository.gameState == 2 && DataRepository.taskStatus >= 100)
        {
            //WriteReport();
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


        // Finding nearest safe zone proximity
        List<float> distToAllSafeZones = new List<float>();
        foreach (GameObject safeZone in allSafeZones)
        {
            distToAllSafeZones.Add(Vector3.Distance(safeZone.transform.position, transform.position));
        }
        distToAllSafeZones.Sort();
        DataRepository.proximityNearestSafeZone = 100 - distToAllSafeZones[0] * 2;
        // Debug.Log("safeZone dist" + DataRepository.proximityNearestSafeZone);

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
            // Debug.Log("Safe Zone detected");
            if (DataRepository.taskStatus < 100)
            {
                DataRepository.taskStatus += taskGenerationTime * Time.deltaTime;
            }
        }
        if (other.gameObject.tag == "EndZone")
        {
            Debug.Log(DataRepository.taskStatus);
            if (DataRepository.taskStatus >= 100)
            {
                DataRepository.gameState = 2;
            }
        }
    }

    private void WriteReport()
    {
        // string reportString = "Report" + Environment.NewLine + "test";
        // File.AppendText("\n");
        //File.WriteAllText(Application.dataPath + "/Report.txt", reportString);
    }
}
