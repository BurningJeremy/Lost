using UnityEngine;

[RequireComponent(typeof(MovementController))]
public class Player : MonoBehaviour
{
    [SerializeField] CameraRig mCameraRigPrefab;

    private PlayerInputAction mPlayerInputActions;

    private MovementController mMovementController;

    CameraRig mCameraRig;

    void Awake()
    {
        mPlayerInputActions = new PlayerInputAction();

        mMovementController = GetComponent<MovementController>();

        mPlayerInputActions = new PlayerInputAction();

        mPlayerInputActions.Gameplay.Jump.performed += mMovementController.PerformJump;
        mPlayerInputActions.Gameplay.Move.performed += mMovementController.HandleMoveInput;
        mPlayerInputActions.Gameplay.Move.canceled += mMovementController.HandleMoveInput;

        mPlayerInputActions.Gameplay.Look.performed += (context) => mCameraRig.SetLookInput(context.ReadValue<Vector2>());
        mPlayerInputActions.Gameplay.Look.canceled += (context) => mCameraRig.SetLookInput(context.ReadValue<Vector2>());


        mCameraRig = Instantiate(mCameraRigPrefab);
        mCameraRig.SetFollowTransform(transform);
    }

     void OnEnable()
    {
        mPlayerInputActions.Enable();
    }

    void OnDisable()
    {
        mPlayerInputActions.Disable();
    }
}
