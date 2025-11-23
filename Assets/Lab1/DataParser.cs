using System.Collections;
using UnityEngine.Networking;
using UnityEngine;
using System;

public class DataParser : MonoBehaviour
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

    private string apiUrl = "https://api.jsonstorage.net/v1/json/9de6744b-c72e-4313-8dfd-db60e6d657ad/42c99878-591d-46d3-86f9-57a650f749af";
    public float updateInterval = 1.1f;

    private Vector3 targetPosition;
    private bool needsRotation = false;
    private bool canMove = false;
    private CoordinateData lastData;
    private Workspace workspaceBounds;

    public Vector3 CurrentTargetPosition => targetPosition;
    public bool IsMoving => canMove;
    public Workspace WorkspaceBounds => workspaceBounds;

    private void Start()
    {
        StartCoroutine(ContinuousDataRead());
    }

    IEnumerator ContinuousDataRead()
    {
        while (true)
        {
            yield return StartCoroutine(GetCoordinatesFromServer());
            yield return new WaitForSeconds(updateInterval);
        }
    }

    IEnumerator GetCoordinatesFromServer()
    {
        using (UnityWebRequest request = UnityWebRequest.Get(apiUrl))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                string json = request.downloadHandler.text;
                try
                {
                    CoordinateData newData = JsonUtility.FromJson<CoordinateData>(json);
                    
                    if (workspaceBounds == null)
                    {
                        workspaceBounds = newData.workspace;
                    }

                    if (IsValidPosition(newData))
                    {
                        lastData = newData;
                        targetPosition = new Vector3(
                            newData.axes.x.current,
                            newData.axes.y.current,
                            newData.axes.z.current
                        );
                        needsRotation = true;
                        canMove = false;
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogError(e.Message);
                }
            }
            else
            {
                Debug.LogError(request.error);
            }
        }
    }

    void Update()
    {
        if (lastData != null)
        {
            if (needsRotation)
            {
                RotateTowardsTarget();
            }
            else if (canMove)
            {
                MoveToTarget();
            }
        }
    }

    void RotateTowardsTarget()
    {
        Vector3 direction = (targetPosition - transform.position).normalized;
    
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction) * Quaternion.Euler(0, -90, 0);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, lastData.vehicle.rotation_speed * Time.deltaTime);

            float angle = Quaternion.Angle(transform.rotation, targetRotation);
            if (angle < 1f)
            {
                needsRotation = false;
                canMove = true;
            }
        }
    }

    void MoveToTarget()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, lastData.vehicle.speed * Time.deltaTime);
    }

    bool IsValidPosition(CoordinateData data)
    {
        return data.axes.x.current >= data.axes.x.min && 
               data.axes.x.current <= data.axes.x.max && 
               data.axes.z.current >= data.axes.z.min && 
               data.axes.z.current <= data.axes.z.max;
    }

    void OnDrawGizmos()
    {
        if (workspaceBounds != null)
        {
            Gizmos.color = Color.yellow;
            Vector3 center = new Vector3(
                (workspaceBounds.min_x + workspaceBounds.max_x) / 2,
                workspaceBounds.fixed_y,
                (workspaceBounds.min_z + workspaceBounds.max_z) / 2
            );
            Vector3 size = new Vector3(
                workspaceBounds.max_x - workspaceBounds.min_x,
                0.1f,
                workspaceBounds.max_z - workspaceBounds.min_z
            );
            Gizmos.DrawWireCube(center, size);
        }

        if (canMove || needsRotation)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(targetPosition, Vector3.one * 0.3f);
            Gizmos.DrawLine(transform.position, targetPosition);
            
            Gizmos.color = Color.red;
            Gizmos.DrawRay(transform.position, transform.forward * 2f);
        }
    }
}