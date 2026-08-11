using UnityEngine;

public class MainCameraController : MonoBehaviour
{
    [Header("カメラの設定")]
    [SerializeField] private Transform _neck; // プレイヤーの首のTransformを格納する変数
    [SerializeField] private float _mouseSensitivity = 2.0f; // マウス感度
    [SerializeField] private float _minVerticalAngle = -90.0f; // カメラの最小垂直角度
    [SerializeField] private float _maxVerticalAngle = 90.0f;  // カメラの最大垂直角度

    private float _verticalAngle = 0.0f; // カメラの垂直角度を格納する変数

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // マウスカーソルを非表示にしてロックする
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        // マウスの入力を取得
        float mouseX = Input.GetAxis("Mouse X") * _mouseSensitivity; // 水平方向のマウス入力
        float mouseY = Input.GetAxis("Mouse Y") * _mouseSensitivity; // 垂直方向のマウス入力

        // プレイヤーの回転
        transform.Rotate(0, mouseX, 0); // プレイヤーの左右回転を取得

        // 首の回転
        _verticalAngle -= mouseY; // 垂直方向の回転を計算
        _verticalAngle = Mathf.Clamp(_verticalAngle, _minVerticalAngle, _maxVerticalAngle); // 垂直角度を制限
        _neck.localRotation = Quaternion.Euler(_verticalAngle, 0, 0);                       // 首の回転を設定
    }
}
