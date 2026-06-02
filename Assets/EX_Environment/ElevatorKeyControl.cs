using UnityEngine;

public class ElevatorKeyControl : MonoBehaviour
{
    public EX_Actor_Animation elevatorAnim;

    void Update()
    {
        // 按下向上键，让电梯上升
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            elevatorAnim.SetInteger("ElevatorState", 1);
        }
        // 按下向下键，让电梯下降
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            elevatorAnim.SetInteger("ElevatorState", 2);
        }
        // 按下空格键，让电梯停住
        if (Input.GetKeyDown(KeyCode.Space))
        {
            elevatorAnim.SetInteger("ElevatorState", 0);
        }
    }
}