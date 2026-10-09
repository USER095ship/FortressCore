using UnityEngine;

public class OrbitCamera : MonoBehaviour
{
    [Header("Center_point_of_the_turn")]
    [SerializeField] private Transform target;

    [Header("Distance_from_the_center")]
    [SerializeField] private float orbitRadius = 40f;

    [SerializeField] private float height = 25f;

    [Header("Turning_speed(degrees/second)")]
    [SerializeField] private float orbitSpeed = 5f;

    [Header("Smoothness_of_camera_movement")]
    [SerializeField] private float rotationSmooth = 5f;

    [SerializeField] private bool clockwise = true;

    private float angle;


    private void Start()
    {
        if (target == null)
        {
            Debug.LogWarning("OrbitCamera：Targetが設定されていません。");
            enabled = false;
            return;
        }

        // 現在位置から初期角度を計算
        Vector3 offset = transform.position - target.position;

        angle = Mathf.Atan2(offset.z, offset.x) * Mathf.Rad2Deg;
    }


    private void LateUpdate()
    {
        if (target == null)
            return;

        // 旋回
        float direction = clockwise ? 1f : -1f;

        angle += orbitSpeed * direction * Time.deltaTime;


        // 円周上の位置を計算
        float rad = angle * Mathf.Deg2Rad;

        Vector3 offset = new Vector3(
            Mathf.Cos(rad) * orbitRadius,
            height,
            Mathf.Sin(rad) * orbitRadius
        );


        // カメラ位置
        Vector3 targetPosition = target.position + offset;

        transform.position = targetPosition;


        // 中心を見る
        Vector3 lookDirection =
            target.position - transform.position;

        if (lookDirection != Vector3.zero)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(lookDirection);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSmooth * Time.deltaTime
            );
        }
    }
}