using UnityEngine;
using System;

public class LookAtCamera : MonoBehaviour
{
    // Switch
    private enum Mode
    {
        LookAt,
        LookAtInverted,
    }

    [SerializeField] private Mode mode;

    private void LateUpdate()
    {
        switch (mode)
        {
            case Mode.LookAt:
                transform.LookAt(Camera.main.transform);
                break;
            case Mode.LookAtInverted:
                Vector3 directionToCamera = transform.position - Camera.main.transform.position;
                transform.LookAt(transform.position + directionToCamera);
                break;
        }
    }
}
