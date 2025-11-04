using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Legs : MonoBehaviour
{
    [SerializeField] SimpleFPSController owner;
    [SerializeField] float transitionSpeed = 2f; // 过渡速度

    private bool isLookingDown = false;
    private float targetMaxLookAngle;

    void Update()
    {
        // 平滑过渡到目标角度
        if (Mathf.Abs(owner.maxLookAngle - targetMaxLookAngle) > 0.1f)
        {
            owner.maxLookAngle = Mathf.Lerp(
                owner.maxLookAngle,
                targetMaxLookAngle,
                Time.deltaTime * transitionSpeed
            );
        }
        else
        {
            owner.maxLookAngle = targetMaxLookAngle;
        }
    }

    public void SetMaxLook()
    {
        isLookingDown = true;
        targetMaxLookAngle = 20f;
    }

    public void ResetMaxLook()
    {
        isLookingDown = false;
        targetMaxLookAngle = 76f;
    }

}
