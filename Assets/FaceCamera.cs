using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    public Camera cam;

    void LateUpdate()
    {
        if (cam == null)
            return;

        // 让UI正面朝向相机
        transform.rotation = Quaternion.LookRotation(transform.position - cam.transform.position);
    }
}
