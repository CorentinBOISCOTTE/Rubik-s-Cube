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
    
    private Vector3 lastMousePos;
    private bool isDragging = false;
    private bool justStartedDragging = false;

    // Start is called before the first frame update
    void Start()
    {
        this.gameObject.transform.rotation = Quaternion.identity;
        lastMousePos = Input.mousePosition;
    }

    // Update is called once per frame
    void Update()
    {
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
        Vector3 rotationAxis = new Vector3(mouseDelta.y * -1, mouseDelta.x, 0);
        float angle = mouseDelta.magnitude * Time.deltaTime * -0.1f;
        Quaternion rotation = new Quaternion(rotationAxis.x * Mathf.Sin(angle / 2f), rotationAxis.y * Mathf.Sin(angle / 2f), rotationAxis.z * Mathf.Sin(angle / 2f), Mathf.Cos(angle / 2f));
        rotation *= this.transform.rotation;
        if (mouseDelta.magnitude > 0.1f)
            this.gameObject.transform.rotation = rotation;
        lastMousePos = Input.mousePosition;
    }
}
