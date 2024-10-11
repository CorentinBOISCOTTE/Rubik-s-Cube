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

    [HideInInspector] public int cubeSize = 3;
    [HideInInspector] public float zoomSpeed = 500f;

    public void Awake()
    {
        if (Instance)
        {
            Destroy(this);
            return;
        }
        //DontDestroyOnLoad(this);
        Instance = this;
    }
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
