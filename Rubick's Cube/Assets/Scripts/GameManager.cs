using System.Collections;
using System.Collections.Generic;
using TMPro;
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

    [SerializeField] private TextMeshProUGUI sizeText;
    [SerializeField] private Canvas hudCanvas;
    [SerializeField] private Canvas menuCanvas;
    
    [HideInInspector] public int cubeSize = 3;
    [HideInInspector] public bool isInMenu = false;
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
        sizeText.text = cubeSize.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        cubeSize = Mathf.Clamp(cubeSize, 2, 10);
    }

    public void GetSizeSliderValue(float value)
    {
        cubeSize = (int)value + 2;
        sizeText.text = cubeSize.ToString();
    }

    public void ShowMenu()
    {
        menuCanvas.gameObject.SetActive(true);
        hudCanvas.gameObject.SetActive(false);
        isInMenu = true;
    }

    public void HideMenu()
    {
        menuCanvas.gameObject.SetActive(false);
        hudCanvas.gameObject.SetActive(true);
        isInMenu = false;
    }
}
