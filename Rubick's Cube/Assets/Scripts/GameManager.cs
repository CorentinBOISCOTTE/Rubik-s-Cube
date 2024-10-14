using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private static GameManager Instance;
    public static GameManager Get
    {
        get
        {
            return Instance;
        }
    }

    public int cubeSize;
    public float zoomSpeed = 500f;
    public float minDragSpeed;
    public float maxDragSpeed;

    public void Awake()
    {
        if (Instance)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }
    
    // Start is called before the first frame update
    void Start()
    {
        cubeSize = Mathf.Clamp(cubeSize, 2, 10);
    }

    // Update is called once per frame
    void Update()
    {
        cubeSize = Mathf.Clamp(cubeSize, 2, 10);
    }
}
