using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZoomCamera : MonoBehaviour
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
    
    [SerializeField] private Camera camera;
    private float zoomSpeed;
    private Vector3 newCameraPos;

    void Start()
    {
        newCameraPos = camera.gameObject.transform.position;
    }
    
    void Update()
    {
        zoomSpeed = gameManager.zoomSpeed;
        newCameraPos.z += Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
        newCameraPos.z = Mathf.Clamp(newCameraPos.z, Mathf.NegativeInfinity, 0f);
        camera.gameObject.transform.position = newCameraPos;
    }
}
