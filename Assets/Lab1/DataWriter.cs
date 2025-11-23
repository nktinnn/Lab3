using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using System;

public class DataWriter : MonoBehaviour
{
    [Serializable]
    public class AxisData
    {
        public float current;
        public float min;
        public float max;
        public string units;
    }

    [Serializable]
    public class Axes
    {
        public AxisData x;
        public AxisData y;
        public AxisData z;
    }

    [Serializable]
    public class Workspace
    {
        public float min_x;
        public float max_x;
        public float min_z;
        public float max_z;
        public float fixed_y;
    }

    [Serializable]
    public class Vehicle
    {
        public string type;
        public string status;
        public float speed;
        public float rotation_speed;
    }

    [Serializable]
    public class CoordinateData
    {
        public Workspace workspace;
        public Axes axes;
        public Vehicle vehicle;
        public string timestamp;
    }

    private string updateUrl = "https://api.jsonstorage.net/v1/json/9de6744b-c72e-4313-8dfd-db60e6d657ad/42c99878-591d-46d3-86f9-57a650f749af?apiKey=acd9e551-5e24-4cf2-9637-b57a5974c02a";
    public float updateInterval = 1f;

    private Workspace workspace;

    private void Start()
    {
        workspace = new Workspace
        {
            min_x = -7.7f,
            max_x = 8f,
            min_z = -33.5f,
            max_z = -23f,
            fixed_y = 1f
        };

        StartCoroutine(ContinuousDataUpdate());
    }

    IEnumerator ContinuousDataUpdate()
    {
        yield return new WaitForSeconds(1f);
        
        while (true)
        {
            yield return StartCoroutine(UpdateCoordinatesOnServer());
            yield return new WaitForSeconds(updateInterval);
        }
    }

    IEnumerator UpdateCoordinatesOnServer()
    {
        CoordinateData newData = CreateCoordinateData();

        string jsonData = JsonUtility.ToJson(newData);
        
        using (UnityWebRequest request = UnityWebRequest.Put(updateUrl, jsonData))
        {
            request.method = "PUT";
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Accept", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log($"Записано: X={newData.axes.x.current:F1}, Z={newData.axes.z.current:F1}");
            }
            else
            {
                Debug.LogError($"Ошибка: {request.error}");
            }
        }
    }

    CoordinateData CreateCoordinateData()
    {
        float randomX = UnityEngine.Random.Range(workspace.min_x, workspace.max_x);
        float randomZ = UnityEngine.Random.Range(workspace.min_z, workspace.max_z);

        float speed = UnityEngine.Random.Range(2f, 4f);
        float rotationSpeed = UnityEngine.Random.Range(2f, 3f);

        return new CoordinateData
        {
            workspace = workspace,
            axes = new Axes
            {
                x = new AxisData
                {
                    current = randomX,
                    min = workspace.min_x,
                    max = workspace.max_x,
                    units = "meters"
                },
                y = new AxisData
                {
                    current = workspace.fixed_y,
                    min = workspace.fixed_y,
                    max = workspace.fixed_y,
                    units = "meters"
                },
                z = new AxisData
                {
                    current = randomZ,
                    min = workspace.min_z,
                    max = workspace.max_z,
                    units = "meters"
                }
            },
            vehicle = new Vehicle
            {
                type = "forklift",
                status = "moving",
                speed = speed,
                rotation_speed = rotationSpeed
            },
            timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
        };
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(UpdateCoordinatesOnServer());
        }
    }
}