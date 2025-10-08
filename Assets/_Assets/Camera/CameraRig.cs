using System;
using UnityEditor.Search;
using UnityEngine;

public class CameraRig : MonoBehaviour
{
    Transform  mFollowTransform;
    [SerializeField] float mHeightOffset = 0.5f;
    [SerializeField] float mFollowLerpRate = 20f;

    [SerializeField] Transform mYawtransform;

    [SerializeField] Transform mPitchtransform;

    [SerializeField] float mRotationRate;

    [SerializeField] float mPitchMin = -89f;

    [SerializeField] float mPitchMax = 89f;


    Vector2 mLookInput;

    float mPitch;

    public void SetLookInput(Vector2 lookInput)
    {
        mLookInput = lookInput;
    }

    public void SetFollowTransform(Transform followTransform)
    {
        mFollowTransform = followTransform;

    }

    void LateUpdate()
    {
        transform.position = Vector3.Lerp(transform.position, mFollowTransform.position + mHeightOffset * Vector3.up, mFollowLerpRate * Time.deltaTime);

        mYawtransform.rotation *= Quaternion.AngleAxis(mLookInput.x * mRotationRate * Time.deltaTime, Vector3.up);

        mPitch = mPitch + mRotationRate * Time.deltaTime * mLookInput.y;
        mPitch = Math.Clamp(mPitch, mPitchMin, mPitchMax);
        mPitchtransform.localEulerAngles = new Vector3(mPitch, 0f, 0f);
    }
}
