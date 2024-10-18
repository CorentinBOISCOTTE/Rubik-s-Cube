using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RubicksCube : MonoBehaviour
{
    private GameManager mGameManager;

    private GameManager gameManager
    {
        get
        {
            if (!mGameManager)
                mGameManager = GameManager.Get;
            return mGameManager;
        }
    }

    [SerializeField] private GameObject cubePrefab;
    
    private Vector3 lastMousePos;
    private bool isDragging = false;
    private bool justStartedDragging = false;
    private int nbCubes;
    private List<GameObject> cubes = new List<GameObject>();
    
    private bool rotationInProgress = false; // Prevents simultaneous face rotations
    private Vector3 dragAxis; // Axis of rotation based on face being dragged
    private List<GameObject> layerCubes = new List<GameObject>(); // Cubes in the layer being rotated
    private Quaternion originalRotation; // Store the original rotation for snapping
    private bool isDraggingFace = false;

    // Start is called before the first frame update
    void Start()
    {
        this.gameObject.transform.rotation = Quaternion.identity;
        lastMousePos = Input.mousePosition;
        nbCubes = gameManager.cubeSize;
        nbCubes = Mathf.Clamp(nbCubes, 2, 10);
        LoadCube();
    }

    // Update is called once per frame
    void Update()
    {
        nbCubes = gameManager.cubeSize;
        
        if (Input.GetMouseButtonDown(0)) // Start face drag
        {
            RaycastHit hit;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out hit))
            {
                StartFaceDrag(hit.collider.gameObject, hit.normal);
            }
        }
        else if (Input.GetMouseButton(0) && isDraggingFace) // Rotate face with drag
        {
            Vector2 mouseDelta = Input.mousePosition - lastMousePos;
            RotateFaceWithMouse(mouseDelta);
        }
        else if (Input.GetMouseButtonUp(0)) // End drag
        {
            SnapRotation(); // Snap rotation to 90 degrees
            isDraggingFace = false;
        }
        
        if (Input.GetMouseButtonDown(1))
        {
            isDragging = true;
            justStartedDragging = true;
        }
        else if (Input.GetMouseButtonUp(1))
            isDragging = false;
        
        Drag();
        
        lastMousePos = Input.mousePosition;
    }

    private void Drag()
    {
        if (!isDragging)
            return;
        Vector2 mouseDelta = Input.mousePosition - lastMousePos;
        if (justStartedDragging)
        {
            mouseDelta = Vector2.zero;
            justStartedDragging = false;
        }

        if (mouseDelta.magnitude < gameManager.minDragSpeed)
        {
            float multiplyer = gameManager.minDragSpeed / mouseDelta.magnitude;
            mouseDelta *= multiplyer;
        }
        else if (mouseDelta.magnitude > gameManager.maxDragSpeed)
        {
            float multiplyer = gameManager.maxDragSpeed / mouseDelta.magnitude;
            mouseDelta *= multiplyer;
        }
        
        if (mouseDelta.magnitude > 0.1f)
        {
            Vector3 rotationAxis = new Vector3(mouseDelta.y * -1, mouseDelta.x, 0);
            float angle = mouseDelta.magnitude * Time.deltaTime * -0.1f;
            Quaternion rotation = new Quaternion(rotationAxis.x * Mathf.Sin(angle / 2f), rotationAxis.y * Mathf.Sin(angle / 2f), rotationAxis.z * Mathf.Sin(angle / 2f), Mathf.Cos(angle / 2f));
            this.transform.rotation = rotation * this.transform.rotation;
        }
    }

    private void LoadCube()
    {
        this.transform.rotation = Quaternion.identity;  
        if (cubes.Count > 0)
        {
            foreach (GameObject cube in cubes)
            {
                Destroy(cube);
            }
            cubes.Clear();
        }
        for (int i = 0; i < nbCubes; i++)
        {
            for (int j = 0; j < nbCubes; j++)
            {
                for (int k = 0; k < nbCubes; k++)
                {
                    float offset = (nbCubes - 1) / 2.0f;
                    Vector3 cubePos = this.gameObject.transform.position + new Vector3(i - offset, j - offset, k - offset);
                    GameObject cube = Instantiate(cubePrefab);
                    cube.transform.position = cubePos;
                    cube.transform.rotation = this.gameObject.transform.rotation;
                    cube.transform.parent = this.gameObject.transform;
                    cubes.Add(cube);
                }
            }
        }
    }
    
    private void StartFaceDrag(GameObject clickedCube, Vector3 normal)
    {
        Debug.Log("Start dragging face on cube: " + clickedCube.name);

        isDraggingFace = true;
        layerCubes.Clear(); // Clear the previous layer cubes

        // Determine the drag axis based on the normal of the clicked face
        dragAxis = Vector3.zero;
        if (Mathf.Abs(normal.x) > Mathf.Abs(normal.y) && Mathf.Abs(normal.x) > Mathf.Abs(normal.z)) // X Axis
        {
            dragAxis = Vector3.right * Mathf.Sign(normal.x);
        }
        else if (Mathf.Abs(normal.y) > Mathf.Abs(normal.x) && Mathf.Abs(normal.y) > Mathf.Abs(normal.z)) // Y Axis
        {
            dragAxis = Vector3.up * Mathf.Sign(normal.y);
        }
        else if (Mathf.Abs(normal.z) > Mathf.Abs(normal.x) && Mathf.Abs(normal.z) > Mathf.Abs(normal.y)) // Z Axis
        {
            dragAxis = Vector3.forward * Mathf.Sign(normal.z);
        }

        // Store original rotation for snapping later
        originalRotation = transform.rotation;

        // Find the cubes in the same layer based on the drag axis
        Vector3 clickedPos = clickedCube.transform.localPosition;

        foreach (GameObject cube in cubes)
        {
            Vector3 localPos = cube.transform.localPosition;

            if (dragAxis == Vector3.right && Mathf.Abs(localPos.x - clickedPos.x) < 0.1f)
            {
                layerCubes.Add(cube);
            }
            else if (dragAxis == Vector3.up && Mathf.Abs(localPos.y - clickedPos.y) < 0.1f)
            {
                layerCubes.Add(cube);
            }
            else if (dragAxis == Vector3.forward && Mathf.Abs(localPos.z - clickedPos.z) < 0.1f)
            {
                layerCubes.Add(cube);
            }
        }
    }

    
    private void RotateFaceWithMouse(Vector2 dragDelta)
    {
        if (layerCubes.Count == 0 || rotationInProgress)
            return;

        // Check if the mouse is moving enough to consider rotation
        if (dragDelta.magnitude < 0.1f)
            return;

        rotationInProgress = true; // Lock rotation while moving

        // Create a temporary parent to rotate the layer
        GameObject tempParent = new GameObject("TempParent");
        tempParent.transform.position = this.transform.position;

        // Parent all cubes in the layer to the temporary parent
        foreach (GameObject cube in layerCubes)
        {
            cube.transform.SetParent(tempParent.transform, true);
        }

        // Calculate rotation speed and axis
        float angle = dragDelta.magnitude * -0.1f * Time.deltaTime; // Control the rotation speed
        Vector3 rotationAxis = transform.TransformDirection(dragAxis);

        // Create a quaternion rotation
        Quaternion rotation = new Quaternion(rotationAxis.x * Mathf.Sin(angle / 2f), rotationAxis.y * Mathf.Sin(angle / 2f), rotationAxis.z * Mathf.Sin(angle / 2f), Mathf.Cos(angle / 2f));

        // Apply the rotation to the temporary parent
        tempParent.transform.rotation = rotation * tempParent.transform.rotation;

        // Reparent the cubes after the rotation
        foreach (GameObject cube in layerCubes)
        {
            cube.transform.SetParent(this.transform, true);
        }

        // Destroy the temporary parent
        Destroy(tempParent);

        rotationInProgress = false; // Allow new rotations once the current one is done
    }

    
    private void SnapRotation()
    {
        if (layerCubes.Count == 0)
            return;
        
        GameObject tempParent = new GameObject("TempParent");
        tempParent.transform.position = this.transform.position;

        // Define the possible snap rotations in quaternion without using Quaternion.Euler
        Quaternion[] snapRotations = new Quaternion[]
        {
            Quaternion.identity, // 0 degrees (no rotation)
            new Quaternion(0, Mathf.Sin(90.0f / 2.0f), 0, Mathf.Cos(90.0f / 2.0f)), // 90 degrees around Y-axis
            new Quaternion(0, 1, 0, 0), // 180 degrees around Y-axis
            new Quaternion(0, Mathf.Sin(270.0f / 2.0f), 0, Mathf.Cos(270.0f / 2.0f)) // 270 degrees around Y-axis
        };

        // Snap each cube in the layer to the nearest 90 degrees using only quaternions
        foreach (GameObject cube in layerCubes)
        {
            cube.transform.SetParent(tempParent.transform, true);
        }
        
        Quaternion currentRotation = tempParent.transform.localRotation;
        Quaternion closestRotation = snapRotations[0];
        float closestAngle = Quaternion.Angle(currentRotation, closestRotation);

        // Find the closest snap rotation
        foreach (Quaternion snapRotation in snapRotations)
        {
            float angle = Quaternion.Angle(currentRotation, snapRotation);
            if (angle < closestAngle)
            {
                closestAngle = angle;
                closestRotation = snapRotation;
            }
        }
        
        tempParent.transform.rotation = closestRotation * tempParent.transform.rotation;
        
        foreach (GameObject cube in layerCubes)
        {
            cube.transform.SetParent(this.transform, true);
        }
        Destroy(tempParent);
    }


}
