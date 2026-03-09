using UnityEngine;

public class ElevatorManager : MonoBehaviour
{
    public static ElevatorManager Instance; 
    public ElevatorController[] elevators; 

    void Awake()
    {
        Instance = this;
    }
    public void CallElevator(int floor)
    {
        ElevatorController closest = GetClosestElevator(floor);

        if (closest != null)
        {
            closest.AddRequest(floor);
        }
    }
    ElevatorController GetClosestElevator(int floor)
    {
        ElevatorController closestElevator = null;
        int minDistance = int.MaxValue;

        foreach (ElevatorController lift in elevators)
        {
            int distance = Mathf.Abs(lift.currentFloor - floor);

            if (distance < minDistance)
            {
                minDistance = distance;
                closestElevator = lift;
            }
        }

        return closestElevator;
    }
}