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
        if (Input.GetMouseButtonDown(1))
        {
            isDragging = true;
            justStartedDragging = true;
        }
        else if (Input.GetMouseButtonUp(1))
            isDragging = false;
        
        Drag();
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
        Vector3 rotationAxis = new Vector3(mouseDelta.y * -1, mouseDelta.x, 0);
        float angle = mouseDelta.magnitude * Time.deltaTime * -0.1f;
        Quaternion rotation = new Quaternion(rotationAxis.x * Mathf.Sin(angle / 2f), rotationAxis.y * Mathf.Sin(angle / 2f), rotationAxis.z * Mathf.Sin(angle / 2f), Mathf.Cos(angle / 2f));
        rotation *= this.transform.rotation;
        if (mouseDelta.magnitude > 0.1f)
            this.gameObject.transform.rotation = rotation;
        lastMousePos = Input.mousePosition;
    }

    private void LoadCube()
    {
        this.transform.rotation = Quaternion.identity;  
        if (cubes.Count > 0)
        {
            foreach (GameObject cube in cubes)
            {
                cubes.Remove(cube);
                Destroy(cube);
            }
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
}
