using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.HighDefinition;

[RequireComponent(typeof(CharacterController))]
public class MovementController : MonoBehaviour
{
    [SerializeField] float mJumpSpeed = 15f;
    [SerializeField] float mMaxFallSpeed = 50f;

    [SerializeField] float mMaxMoveSpeed = 5f;
    [SerializeField] float mGroundMoveSpeedAcceleration = 40f;
    [SerializeField] float mAirMoveSpeedAcceleration = 5f;
    [SerializeField] float mTurnLerpRate = 40f;
    [SerializeField] float mAirCheckRadius = 0.5f;

    [SerializeField] LayerMask mAirCheckLayerMask = 1;

    private CharacterController mCharacterController;
    private Animator mAnimator;

    private Vector3 mVerticalVelocity;

    private Vector3 mHotizontalVeloticy;

    private Vector2 mMoveInput;

    private bool mShouldTryJump;

    private bool mIsInAir;


    void Awake()
    {

        mAnimator = GetComponent<Animator>();
        mCharacterController = GetComponent<CharacterController>();
    }

    public void HandleMoveInput(InputAction.CallbackContext context)
    {
        mMoveInput = context.ReadValue<Vector2>();
        //Debug.Log($"move input is: {mMoveInput}");
    }

    public void PerformJump(InputAction.CallbackContext context)
    {
        Debug.Log($"Jumping!");
        if (!mIsInAir)
        {
            mShouldTryJump = true;
        }
    }

    bool IsInAir()
    {
        if (mCharacterController.isGrounded)
        {
            return false;
        }

        Collider[] airCheckColliders = Physics.OverlapSphere(transform.position, mAirCheckRadius, mAirCheckLayerMask);
        foreach (Collider collider in airCheckColliders)
        {
            if (collider.gameObject != gameObject)
            {
                return false;
            }
        }

        return true;
    }

    void Start()
    {

    }

    void Update()
    {
        mIsInAir = IsInAir();
        UpdateVerticalVelocity();
        UpdateHorizontalVelocity();
        UpdateTransform();
        UpdateAnimation();
    }

    private void UpdateAnimation()
    {
        mAnimator.SetFloat("Speed", mHotizontalVeloticy.magnitude);
        mAnimator.SetBool("Landed", !mIsInAir);
    }

    private void UpdateTransform()
    {
        mCharacterController.Move((mHotizontalVeloticy + mVerticalVelocity) * Time.deltaTime);
        if (mHotizontalVeloticy.sqrMagnitude > 0)
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(mHotizontalVeloticy.normalized, Vector3.up), Time.deltaTime * mTurnLerpRate);
        }

        mAnimator.SetFloat("Speed", mHotizontalVeloticy.magnitude);
    }

    void UpdateHorizontalVelocity()
    {
        Vector3 moveDir = PlayerInputToWorldDir(mMoveInput);

        float acceleration = mCharacterController.isGrounded ? mGroundMoveSpeedAcceleration : mAirMoveSpeedAcceleration;

        if (moveDir.sqrMagnitude > 0)
        {
            mHotizontalVeloticy += moveDir * acceleration * Time.deltaTime;
            mHotizontalVeloticy = Vector3.ClampMagnitude(mHotizontalVeloticy, mMaxMoveSpeed);
        }
        else
        {
            if (mHotizontalVeloticy.sqrMagnitude > 0)
            {
                mHotizontalVeloticy -= mHotizontalVeloticy.normalized * acceleration * Time.deltaTime;
                if (mHotizontalVeloticy.sqrMagnitude < 0.1)
                {
                    mHotizontalVeloticy = Vector3.zero;
                }
            }
        }
    }

    Vector3 PlayerInputToWorldDir(Vector2 inputVal)
    {
        Vector3 rightDir = Camera.main.transform.right;
        Vector3 fwdDir = Vector3.Cross(rightDir, Vector3.up);

        return rightDir * inputVal.x + fwdDir * inputVal.y;
    }

    private void UpdateVerticalVelocity()
    {
        if (mShouldTryJump && !mIsInAir)
        {
            mVerticalVelocity.y = mJumpSpeed;
            mAnimator.SetTrigger("Jump");
            mShouldTryJump = false;
            return;
        }

        if (mCharacterController.isGrounded)
        {
            mAnimator.ResetTrigger("Jump");
            mVerticalVelocity.y = -1f;
            return;
        }

        if (mVerticalVelocity.y > -mMaxFallSpeed)
        {
            mVerticalVelocity.y += Physics.gravity.y * Time.deltaTime;
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = mIsInAir ? Color.red : Color.green;
        Gizmos.DrawSphere(transform.position, mAirCheckRadius);
    }
}

    

