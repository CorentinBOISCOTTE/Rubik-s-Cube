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
    private GameObject tempParent; // Temp parent for rotating the layer

    [SerializeField] private float rotationSpeed = 100.0f; // Speed of rotation during drag
    [SerializeField] private float minDragSpeed = 1f; // Minimum drag speed
    [SerializeField] private float maxDragSpeed = 10f; // Maximum drag speed
    private float accumulatedAngle = 0f;

    [SerializeField] private float snappingSpeed = 5f; // Speed for smooth snapping
    [SerializeField] private Material highlightMaterial; // Material for highlighting dragged face
    private Material defaultMaterial; // Store the original material for cubes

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

        if (Input.GetMouseButtonDown(0) && !isDragging) // Start face drag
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
            isDraggingFace = false;
            EndFaceDrag();
        }

        if (Input.GetMouseButtonDown(1) && !isDraggingFace)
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
        isDraggingFace = true;
        layerCubes.Clear();

        Vector3 localNormal = transform.InverseTransformDirection(normal);
        DetermineDragAxis(localNormal);

        Vector3 clickedPos = clickedCube.transform.localPosition;
        FindLayerCubes(clickedPos);

        // Store the original material and apply the highlight material
        defaultMaterial = clickedCube.GetComponent<Renderer>().material;
        HighlightLayerCubes(true);

        lastMousePos = Input.mousePosition; // Save the mouse position for delta calculation

        // Create a temporary parent to rotate the layer
        tempParent = new GameObject("TempParent");
        tempParent.transform.position = this.transform.position;

        foreach (GameObject cube in layerCubes)
        {
            cube.transform.SetParent(tempParent.transform, true);
        }
    }

    private void DetermineDragAxis(Vector3 localNormal)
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
    }

    private void FindLayerCubes(Vector3 clickedPos)
    {
        float tolerance = 0.05f;
        foreach (GameObject cube in cubes)
        {
            Vector3 localPos = cube.transform.localPosition;
            if (Mathf.Abs(localPos.x - clickedPos.x) < tolerance && dragAxis == Vector3.right ||
                Mathf.Abs(localPos.y - clickedPos.y) < tolerance && dragAxis == Vector3.up ||
                Mathf.Abs(localPos.z - clickedPos.z) < tolerance && dragAxis == Vector3.forward)
            {
                layerCubes.Add(cube);
            }
        }
    }

    private void RotateFaceWithMouse(Vector2 dragDelta)
    {
        if (layerCubes.Count == 0 || tempParent == null) return;

        float angle = dragDelta.magnitude * Time.deltaTime * rotationSpeed;
        if (dragDelta.y < 0f) angle *= -1f; // Invert the angle based on the drag direction

        Quaternion rotation = Quaternion.AngleAxis(angle, transform.TransformDirection(dragAxis));
        tempParent.transform.rotation = rotation * tempParent.transform.rotation;

        // Accumulate angle for snapping
        accumulatedAngle += angle;
    }

    private void EndFaceDrag()
    {
        isDraggingFace = false;

        if (tempParent != null)
        {
            SnapToNearest90Degrees(); // Fix applied here
            HighlightLayerCubes(false); // Remove highlighting
            Destroy(tempParent);
        }
    }

    private void SnapToNearest90Degrees()
    {
        if (layerCubes.Count == 0) return;

        // Calculate the accumulated angle and snap to the nearest 90 degrees
        float snappedAngle = Mathf.Round(accumulatedAngle / 90f) * 90f;

        // Get the final rotation we want to snap to
        Quaternion targetRotation = Quaternion.AngleAxis(snappedAngle, dragAxis);

        // Start the snapping coroutine to smoothly rotate
        StartCoroutine(SmoothSnap(targetRotation));
    }

    private IEnumerator SmoothSnap(Quaternion targetRotation)
    {
        // Smoothly rotate the temporary parent to the target rotation
        while (Quaternion.Angle(tempParent.transform.rotation, targetRotation) > 0.1f)
        {
            tempParent.transform.rotation = Quaternion.Lerp(tempParent.transform.rotation, targetRotation, Time.deltaTime * snappingSpeed);
            yield return null;
        }

        // Once the rotation is complete, we snap it to the target rotation to avoid any precision issues
        tempParent.transform.rotation = targetRotation;

        // Now re-parent the cubes back to the Rubik's Cube and make sure their rotation is preserved
        foreach (GameObject cube in layerCubes)
        {
            // Calculate the world-space rotation before un-parenting
            Quaternion cubeWorldRotation = cube.transform.rotation;

            // Un-parent from tempParent and re-parent to the Rubik's Cube
            cube.transform.SetParent(this.transform, true);

            // Apply the saved world-space rotation to preserve their orientation after re-parenting
            cube.transform.rotation = cubeWorldRotation;
        }

        // Destroy the temporary parent after safely re-parenting all the cubes
        Destroy(tempParent);

        // Reset accumulated angle after snapping
        accumulatedAngle = 0f;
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
