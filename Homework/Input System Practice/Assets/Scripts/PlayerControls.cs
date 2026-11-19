using UnityEngine;
using UnityEngine.InputSystem;
using UnityEditor.Build;

public class PlayerControls : MonoBehaviour
{
    GameInputs inputs;

    public void Start()
    {}

 public void OnJump()
    {
        Debug.Log("Jump button pressed");
    }   

public void OnMove(InputValue value)
    {
        Vector2 movement = value.Get<Vector2>();
        Debug.Log("Movement Detected");
        Debug.Log(inputs.Player.Move.ReadValue<Vector2>());
    }
}