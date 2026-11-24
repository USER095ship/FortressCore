using UnityEngine;

public class HPBarCamera : MonoBehaviour
{
    // メインカメラ
    private Camera mainCamera;


    private void Awake()
    {
        // メインカメラを取得
        mainCamera = Camera.main;
    }

    //Updateの後で処理したいのでLateUpdate
    private void LateUpdate()
    {
        // カメラが見つからなければ終了nullチェック
        if (mainCamera == null)
        {
            return;
        }

        //メインカメラのTransformの回転角度ををx,y,zで取得しx,y,zの3つの数値を持つ型cameraRotation変数に代入する
        Vector3 cameraRotation =
            mainCamera.transform.eulerAngles;

        //x,y,zの角度を指定して、回転を作る、今回はx軸、y軸の回転だけ取得して左右方向だけカメラに合わせる
        transform.rotation =
            Quaternion.Euler(
                cameraRotation.x,
                cameraRotation.y,
                0f
            );
    }
}