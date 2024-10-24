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

    private bool rotationInProgress = false;
    private Vector3 dragAxis;
    private List<GameObject> layerCubes = new List<GameObject>();
    private Quaternion originalRotation;
    private bool isDraggingFace = false;
    private GameObject tempParent;
    private bool isSnapping = false;

    [SerializeField] private float rotationSpeed = 100.0f;
    [SerializeField] private float minDragSpeed = 1f;
    [SerializeField] private float maxDragSpeed = 10f;
    private float accumulatedAngle = 0f;

    [SerializeField] private float snappingSpeed = 5f;
    [SerializeField] private Material highlightMaterial;
    private Material defaultMaterial;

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
        if (gameManager.isInMenu)
            return;

        nbCubes = gameManager.cubeSize;

        if (Input.GetMouseButtonDown(0) && !isDragging && !isSnapping)
        {
            RaycastHit hit;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out hit))
            {
                StartFaceDrag(hit.collider.gameObject, hit.normal);
            }
        }
        else if (Input.GetMouseButton(0) && isDraggingFace)
        {
            Vector2 mouseDelta = Input.mousePosition - lastMousePos;
            RotateFaceWithMouse(mouseDelta);
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isDraggingFace = false;
            EndFaceDrag();
        }

        if (Input.GetMouseButtonDown(1) && !isDraggingFace && !isSnapping)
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
            Quaternion rotation = new Quaternion(rotationAxis.x * Mathf.Sin(angle / 2f),
                rotationAxis.y * Mathf.Sin(angle / 2f), rotationAxis.z * Mathf.Sin(angle / 2f), Mathf.Cos(angle / 2f));
            this.transform.rotation = rotation * this.transform.rotation;
        }
    }

    public void LoadCube()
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
                    Vector3 cubePos = this.gameObject.transform.position +
                                      new Vector3(i - offset, j - offset, k - offset);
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
        isDraggingFace = true;
        layerCubes.Clear();

        // Get the clicked cube's local position
        Vector3 clickedPos = clickedCube.transform.localPosition;

        // Determine the local drag axis based on the clicked cube's face normal and its position
        Vector3 localNormal = transform.InverseTransformDirection(normal);
        DetermineDragAxis(localNormal, clickedPos);  // Pass the clicked position

        // Call the updated FindLayerCubes to select the correct layer, including middle layers
        FindLayerCubes(clickedPos, localNormal);

        // Store the default material for highlighting
        defaultMaterial = clickedCube.GetComponent<Renderer>().material;
        HighlightLayerCubes(true);

        lastMousePos = Input.mousePosition;

        // Create a temporary parent object for rotation
        tempParent = new GameObject("TempParent");
        tempParent.transform.position = this.transform.position;

        foreach (GameObject cube in layerCubes)
        {
            cube.transform.SetParent(tempParent.transform, true);
        }
    }

    private void DetermineDragAxis(Vector3 localNormal, Vector3 clickedPos)
    {
        float halfSize = (nbCubes - 1) / 2.0f;

        // Determine the drag axis based on the position of the clicked cube
        if (Mathf.Abs(clickedPos.x) < (halfSize - 0.01f)) // Middle layer check
        {
            dragAxis = Vector3.right * Mathf.Sign(localNormal.x);
        }
        else if (Mathf.Abs(clickedPos.y) < (halfSize - 0.01f)) // Middle layer check
        {
            dragAxis = Vector3.up * Mathf.Sign(localNormal.y);
        }
        else if (Mathf.Abs(clickedPos.z) < (halfSize - 0.01f)) // Middle layer check
        {
            dragAxis = Vector3.forward * Mathf.Sign(localNormal.z);
        }
        else // For outer layers, default to the normal axis
        {
            if (Mathf.Abs(localNormal.x) > Mathf.Abs(localNormal.y) && Mathf.Abs(localNormal.x) > Mathf.Abs(localNormal.z))
            {
                dragAxis = Vector3.right * Mathf.Sign(localNormal.x);
            }
            else if (Mathf.Abs(localNormal.y) > Mathf.Abs(localNormal.x) && Mathf.Abs(localNormal.y) > Mathf.Abs(localNormal.z))
            {
                dragAxis = Vector3.up * Mathf.Sign(localNormal.y);
            }
            else if (Mathf.Abs(localNormal.z) > Mathf.Abs(localNormal.x) && Mathf.Abs(localNormal.z) > Mathf.Abs(localNormal.y))
            {
                dragAxis = Vector3.forward * Mathf.Sign(localNormal.z);
            }
            else
            {
                dragAxis = Vector3.zero; // Fallback in case of unexpected values
            }
        }
    }

    private void FindLayerCubes(Vector3 clickedPos, Vector3 localNormal)
    {
        float tolerance = 0.01f; // Small tolerance to handle floating-point precision issues
        float halfSize = (nbCubes - 1) / 2.0f;

        foreach (GameObject cube in cubes)
        {
            Vector3 localPos = cube.transform.localPosition;

            // Select based on the drag axis
            if (Mathf.Abs(dragAxis.x) > 0.9f) // X-axis
            {
                if (Mathf.Abs(clickedPos.x) < (halfSize - tolerance)) // Middle layer
                {
                    if (Mathf.Abs(localPos.x - clickedPos.x) < tolerance)
                        layerCubes.Add(cube);
                }
                else // Outer layer
                {
                    if (Mathf.Abs(localPos.x - clickedPos.x) < tolerance)
                        layerCubes.Add(cube);
                }
            }
            else if (Mathf.Abs(dragAxis.y) > 0.9f) // Y-axis
            {
                if (Mathf.Abs(clickedPos.y) < (halfSize - tolerance)) // Middle layer
                {
                    if (Mathf.Abs(localPos.y - clickedPos.y) < tolerance)
                        layerCubes.Add(cube);
                }
                else // Outer layer
                {
                    if (Mathf.Abs(localPos.y - clickedPos.y) < tolerance)
                        layerCubes.Add(cube);
                }
            }
            else if (Mathf.Abs(dragAxis.z) > 0.9f) // Z-axis
            {
                if (Mathf.Abs(clickedPos.z) < (halfSize - tolerance)) // Middle layer
                {
                    if (Mathf.Abs(localPos.z - clickedPos.z) < tolerance)
                        layerCubes.Add(cube);
                }
                else // Outer layer
                {
                    if (Mathf.Abs(localPos.z - clickedPos.z) < tolerance)
                        layerCubes.Add(cube);
                }
            }
        }
    }


    private void RotateFaceWithMouse(Vector2 dragDelta)
    {
        if (layerCubes.Count == 0 || tempParent == null) return;

        float angle = dragDelta.magnitude * Time.deltaTime * rotationSpeed;

        if (Mathf.Abs(dragDelta.x) < Mathf.Abs(dragDelta.y))
            angle *= Mathf.Sign(dragDelta.y) * -1f;
        else
            angle *= Mathf.Sign(dragDelta.x);

        Quaternion rotation = Quaternion.AngleAxis(angle, transform.TransformDirection(dragAxis));
        tempParent.transform.rotation = rotation * tempParent.transform.rotation;

        accumulatedAngle += angle;
    }

    private void EndFaceDrag()
    {
        if (tempParent != null)
        {
            isSnapping = true;
            SnapToNearest90Degrees();
            HighlightLayerCubes(false);
        }
    }

    private void SnapToNearest90Degrees()
    {
        if (layerCubes.Count == 0) return;

        float snappedAngle = Mathf.Round(accumulatedAngle / 90f) * 90f;
        Vector3 worldAxis = transform.TransformDirection(dragAxis);
        Quaternion targetRotation = Quaternion.AngleAxis(snappedAngle, worldAxis);
        StartCoroutine(SmoothSnap(targetRotation));
    }

    private IEnumerator SmoothSnap(Quaternion targetRotation)
    {
        while (Quaternion.Angle(tempParent.transform.rotation, targetRotation) > 0.1f)
        {
            tempParent.transform.rotation = Quaternion.Lerp(tempParent.transform.rotation, targetRotation, Time.deltaTime * snappingSpeed);
            yield return null;
        }

        tempParent.transform.rotation = targetRotation;

        foreach (GameObject cube in layerCubes)
        {
            Quaternion cubeWorldRotation = cube.transform.rotation;
            cube.transform.SetParent(this.transform, true);
            cube.transform.rotation = cubeWorldRotation;
        }

        Destroy(tempParent);
        accumulatedAngle = 0f;

        isSnapping = false;
    }


    private void HighlightLayerCubes(bool highlight)
    {
        foreach (GameObject cube in layerCubes)
        {
            var renderer = cube.GetComponent<Renderer>();
            renderer.material = highlight ? highlightMaterial : defaultMaterial;
        }
    }
}