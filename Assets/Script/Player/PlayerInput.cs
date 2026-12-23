using UnityEngine;

public class PlayerInput : MonoBehaviour
{

    [SerializeField]
    private PlayerController controller;
    private GameInput input;
    private float move;
    
    void Awake()
    {
        input = new GameInput();
    }

    private void OnEnable()
    {
        input.Enable();
    }

    private void OnDisable()
    {
        input.Disable();
    }

    void Update()
    {
        move = input.GamePlay.Move.ReadValue<float>();
        controller.Move(move);

        if (input.GamePlay.Jump.WasPressedThisFrame())
        {
            controller.Jump();
        }

        if (input.GamePlay.Jump.WasReleasedThisFrame())
        {
            controller.JumpRelease();
        }
    }
}
