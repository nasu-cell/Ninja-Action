using UnityEngine;

public class PlayerInput : MonoBehaviour
{

    [SerializeField]
    private PlayerController controller;
    private GameInput input;
    private StageManager stageManager;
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
        if (!stageManager.IsPlaying)
        {
            controller.Move(0);
            return;
        }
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
    public void SetStageManager(StageManager stage)
    {
        stageManager = stage;
    }
}
