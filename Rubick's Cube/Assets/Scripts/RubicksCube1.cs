using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class RubicksCube1 : MonoBehaviour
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
    private List<GameObject> anchors = new List<GameObject>();

    private int nbFaces;
    private int sizeFaces;
    private List<List<List<GameObject>>> faces = new List<List<List<GameObject>>>();

    private bool startFaceDrag = false;
    private bool faceDrag = false;
    private GameObject draggedCube;
    private string dragDirection = "";
    private Vector3 lastMouseDragPos;
    private string dragAxis = "x";
    private List<GameObject> draggedFace = new List<GameObject>();
    private Vector3 previousMousePosition;
    private Vector3 rotAxis = Vector3.zero;

    // Start is called before the first frame update
    void Start()
    {
        this.gameObject.transform.rotation = Quaternion.identity;
        lastMousePos = Input.mousePosition;
        nbCubes = gameManager.cubeSize;
        nbCubes = Mathf.Clamp(nbCubes, 2, 10);
        nbFaces = 3;
        sizeFaces = nbCubes * nbCubes;

        LoadFacesLists();
        LoadCube();
        previousMousePosition = Input.mousePosition;
        //CheckListEmpty(faces[1]);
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

        if (Input.GetKeyDown(KeyCode.Keypad1))
        {
            RotateFace(faces[2][0], new Vector3(0, 0, 1), 90);
        }

        if (Input.GetKeyDown(KeyCode.Keypad2))
        {
            RotateFace(faces[2][0], new Vector3(0, 0, 1), -90);
        }

        if (Input.GetKeyDown(KeyCode.Keypad4))
        {
            RotateFace(faces[1][0], new Vector3(0, 1, 0), 90);
        }

        if (Input.GetKeyDown(KeyCode.Keypad5))
        {
            RotateFace(faces[1][0], new Vector3(0, 1, 0), -90);
        }

        if (Input.GetKeyDown(KeyCode.Keypad8))
        {
            RotateFace(faces[0][0], new Vector3(1, 0, 0), 90);
        }

        if (Input.GetKeyDown(KeyCode.Keypad7))
        {
            RotateFace(faces[0][0], new Vector3(1, 0, 0), -90);
        }


        //Drag Faces
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit)) 
            {
                GameObject cube = hit.transform.gameObject;
                if (cube.tag == "CubeR")
                {
                    GameObject side = null;
                    foreach (Transform t in cube.transform)
                    {
                        if (side == null)
                        {

                            side = t.gameObject;

                        }
                        else if (Vector3.Distance(t.position, hit.point) < Vector3.Distance(side.transform.position, hit.point))
                        {
                            side = t.gameObject;
                        }
                    }
                    lastMouseDragPos = Input.mousePosition;
                    startFaceDrag = true;
                    draggedCube = cube;
                    dragDirection = side.name;
                    Debug.Log(side.name);
                }
                
            }
        }

        if (faceDrag) 
        {
            Vector3 mouseDelta = Input.mousePosition - previousMousePosition;

            previousMousePosition = Input.mousePosition;

            if (mouseDelta.sqrMagnitude > 0.01f)
            {
                Vector3 rotationAxis = new Vector3(-mouseDelta.y, mouseDelta.x, 0);
                float delta = 0;
                if (dragAxis == "x") { delta = -mouseDelta.x; } else if (dragAxis == "y") { delta = mouseDelta.y; }
                float rotationAngle = delta * 100 * Time.deltaTime;
                RotateFace(draggedFace, rotAxis, rotationAngle);
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            faceDrag = false;
            startFaceDrag = false;
            draggedFace = null;
            draggedCube = null;
            dragAxis = "";
            dragDirection = "";
            ReArrangeCubes();
        }

        if (startFaceDrag && faceDrag == false) 
        {
            if (Mathf.Abs(lastMouseDragPos.x-Input.mousePosition.x) > 5)
            {
                //Dragging X
                faceDrag = true;
                Debug.Log("Drag x");
                dragAxis = "x";
                SelectDragFace();
            }
            else if (Mathf.Abs(lastMouseDragPos.y - Input.mousePosition.y) > 5)
            {
                //Draggin Y
                faceDrag = true;
                dragAxis = "y";
                SelectDragFace();
                Debug.Log("Drag y");
            }
        }

    }

    private void SelectDragFace()
    {
        int table1 = 0;
        int table2 = 0;

        if (dragDirection == "Top")
        {
            table1 = 0;
            table2 = 2;
        }
        else if (dragDirection == "Bottom")
        {
            table1 = 0;
            table2 = 2;
        }
        else if (dragDirection == "Left")
        {
            table1 = 1;
            table2 = 2;
        }
        else if (dragDirection == "Right")
        {
            table1 = 1;
            table2 = 2;
        }
        else if (dragDirection == "Front")
        {
            table1 = 0;
            table2 = 1;
        }
        else if (dragDirection == "Back")
        {
            table1 = 1;
            table2 = 0;
        }

        for (int y = 0; y < nbCubes; y++) 
        {
            if (faces[table1][y].Contains(draggedCube))
            {
                if (dragAxis == "x")
                {
                    draggedFace = faces[table1][y];
                    if (table1 == 0)
                    {
                        rotAxis = new Vector3(1, 0, 0);
                    }else if (table1 == 1)
                    {
                        rotAxis = new Vector3(0, 1, 0);
                    }
                    else if (table1 == 2)
                    {
                        rotAxis = new Vector3(0, 0, 1);
                    }
                }
            }

            if (faces[table2][y].Contains(draggedCube))
            {
                if (dragAxis == "y")
                {
                    draggedFace = faces[table2][y];
                    if (table2 == 0)
                    {
                        rotAxis = new Vector3(1, 0, 0);
                    }
                    else if (table2 == 1)
                    {
                        rotAxis = new Vector3(0, 1, 0);
                    }
                    else if (table2 == 2)
                    {
                        rotAxis = new Vector3(0, 0, 1);
                    }
                }
            }
        }

        foreach(GameObject c in draggedFace)
        {
            Debug.Log(c.name);
        }


    }

    private void DragFaces()
    {

    }

    private void LoadFacesLists()
    {
        faces.Clear();
        for (int i = 0; i < nbFaces; i++)
        {
            faces.Add(new List<List<GameObject>>());
            for (int y = 0; y < sizeFaces; y++)
            {
                faces[i].Add(new List<GameObject>());
            }
        }

    }

    private void ListCubes()
    {
        for(int c = 0; c < cubes.Count; c++)
        {
            Debug.Log(cubes[c].name);
        }
    }

    private void ReloadFaceTables()
    {
        for (int i = 0; i < nbCubes; i++)
        {
            for (int j = 0; j < sizeFaces; j++)
            {
                faces[0][i].Add(cubes[j + i*sizeFaces]);

            }
        }


        for (int f = 0; f < nbCubes; f++)
        {
            for (int y = 0; y < nbCubes; y++)
            {
                for (int z = 0; z < nbCubes; z++)
                {
                    faces[1][f].Add(faces[0][y][z + f * nbCubes]);
                }

            }
        }

        for (int c = 0; c < nbCubes; c++)
        {
            for (int v = 0; v < nbCubes * sizeFaces; v += nbCubes)
            {
                faces[2][c].Add(cubes[v + c]);
            }

        }
    }

    private void ReArrangeCubes()
    {
        List<GameObject> cubesTMP = new List<GameObject>();
        for (int c = 0; c < cubes.Count; c++)
        {
            for (int t = 0; t < cubes.Count; t++)
            {
                if (anchors[c].transform.localPosition == cubes[t].transform.localPosition)
                {
                    cubesTMP.Add(cubes[t]);
                }
            }
        }
        cubes = cubesTMP;
        ListCubes();
        LoadFacesLists();
        ReloadFaceTables();

    }

    private void CheckListEmpty(List<List<GameObject>> list) 
    {
        for (int i = 0; i < nbFaces; i++)
        {
            for (int y = 0; y < sizeFaces; y++)
            {
                if (list[i][y])
                {
                    Debug.Log(list[i][y].name);
                }
            }
        }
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

    private void RotateFace(List<GameObject> _list, Vector3 axis, float angleDeg)
    {

        float angleRad = angleDeg * Mathf.Deg2Rad;
        float sinHalfAngle = Mathf.Sin(angleRad / 2);

        Quaternion finalQuaternion = new Quaternion
        (
            axis.normalized.x * sinHalfAngle,
            axis.normalized.y * sinHalfAngle,
            axis.normalized.z * sinHalfAngle,
            Mathf.Cos(angleRad / 2)
        );

        for (int index = 0; index < _list.Count; index++)
        {

            Transform rootTransform = _list[index].transform.parent;
            Vector3 relativePos = rootTransform.InverseTransformPoint(_list[index].transform.position);
            relativePos = finalQuaternion * relativePos;
            _list[index].transform.position = rootTransform.TransformPoint(relativePos);
            _list[index].transform.rotation = rootTransform.rotation * finalQuaternion * Quaternion.Inverse(rootTransform.rotation) * _list[index].transform.rotation;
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

        int anchornb = 0;
        for (int i = 0; i < nbCubes; i++)
        {
            for (int j = 0; j < nbCubes; j++)
            {
                for (int k = 0; k < nbCubes; k++)
                {
                    float offset = (nbCubes - 1) / 2.0f;
                    Vector3 cubePos = this.gameObject.transform.position + new Vector3(i - offset, j - offset, k - offset);
                    GameObject cube = Instantiate(cubePrefab);
                    cube.name = i.ToString() + j.ToString() + k.ToString();
                    cube.transform.position = cubePos;
                    cube.transform.rotation = this.gameObject.transform.rotation;
                    cube.transform.parent = this.gameObject.transform;
                    GameObject anchorEmpty = new GameObject();
                    anchorEmpty.name = "anchor_"+anchornb.ToString();
                    anchorEmpty.transform.position = cubePos;
                    anchorEmpty.transform.rotation = this.gameObject.transform.rotation;
                    anchorEmpty.transform.parent = this.gameObject.transform;
                    anchornb++;
                    anchors.Add(anchorEmpty);
                    cubes.Add(cube);
                    faces[0][i].Add(cube);

                }

            }
        }


        for (int f = 0; f < nbCubes; f++)
        {
            for (int y = 0; y < nbCubes; y++)
            {
                for (int z = 0; z < nbCubes; z++)
                {
                    faces[1][f].Add(faces[0][y][z + f * nbCubes]);
                }

            }
        }

        for (int c = 0; c < nbCubes; c++)
        {
            for (int v = 0; v < nbCubes * sizeFaces; v+=nbCubes)
            {
                faces[2][c].Add(cubes[v + c]);
            }
                
        }



    }
}
