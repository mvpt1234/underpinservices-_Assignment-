using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class ElevatorController : MonoBehaviour
{
    public int currentFloor = 0;          
    public float moveSpeed = 2f;      
    public float[] floorPositions = { -3.9f, -1.5f, 1.0f, 3.5f };

    public AudioSource moveSound;         
    public TextMeshPro floorDisplay;      

    private Queue<int> floorRequests = new Queue<int>();  
    private bool moving = false;                            

    void Start()
    {
        ShowFloor();
    }

    void Update()
    {
        ProcessNextRequest();
    }

    public void AddRequest(int floor)
    {
        if (!floorRequests.Contains(floor))
        {
            floorRequests.Enqueue(floor);
        }
    }
    void ProcessNextRequest()
    {
        if (moving) return;

        if (floorRequests.Count > 0)
        {
            int nextFloor = floorRequests.Dequeue();
            StartCoroutine(MoveElevator(nextFloor));
        }
    }
    IEnumerator MoveElevator(int floor)
    {
        moving = true;

        if (moveSound != null)
            moveSound.Play();

        Vector3 target = new Vector3(
            transform.position.x,
            floorPositions[floor],
            transform.position.z
        );

        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = target;
        currentFloor = floor;

        if (moveSound != null)
            moveSound.Stop();

        ShowFloor();

        moving = false;
    }
    void ShowFloor()
    {
        if (floorDisplay == null) return;

        floorDisplay.text = (currentFloor == 0) ? "G" : currentFloor.ToString();
    }
    public bool IsIdle()
    {
        return !moving;
    }
}