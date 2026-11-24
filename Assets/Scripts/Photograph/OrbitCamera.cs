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
            Debug.LogError("OrbitCamera：Targetが設定されていません。");
            enabled = false;
            return;
        }

        // 現在位置から初期角度を計算
        Vector3 offset = transform.position - target.position;

        // XのズレとZのズレから、ラジアンを計算し
        // *Mathf.Rad2Degで度に変換
        //「真上」から見ると、z,x
        angle = Mathf.Atan2(offset.z, offset.x) * Mathf.Rad2Deg;
    }


    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        // 旋回の方向、基本時計回りにする
        float direction = clockwise ? 1f : -1f;

        // 現在角度を時間の経過で時計回りに変化させる
        angle += orbitSpeed * direction * Time.deltaTime;


        // Deg2Radでラジアンに戻す
        float rad = angle * Mathf.Deg2Rad;

        Vector3 offset = new Vector3(
            // 円の横方向 X軸 の比率を計算し、半径をかける
            Mathf.Cos(rad) * orbitRadius,
            height,
            // 円の縦方向 Z軸 の比率を計算し、半径をかける
            Mathf.Sin(rad) * orbitRadius
        );


        // カメラ位置
        Vector3 targetPosition = target.position + offset;

        transform.position = targetPosition;


        // 中心（target）を見る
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