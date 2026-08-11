using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("プレイヤーの性能")]
    [SerializeField] private float moveSpeed = 5.0f;       // プレイヤーの移動速度
    [SerializeField] private float gravityScale = -9.8f;   // 重力

    [Header("キャラクターコントローラー")]
    [SerializeField] private CharacterController _characterController;

    private Vector3 _velocity;  // 加速度を格納する変数
    private bool _isGrounded;   // 地面に接地しているかどうかを判定する変数

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // 地面に接地しているかどうかを判定
        _isGrounded = _characterController.isGrounded;

        if (_isGrounded && _velocity.y < 0)
        {
            _velocity.y = -2.0f; // 地面に接地している場合速度をリセット
        }

        // 入力を取得
        float horizontal = Input.GetAxis("Horizontal"); // 水平方向の入力を取得
        float vertical = Input.GetAxis("Vertical");     // 垂直方向の入力を取得

        // ローカル座標をワールド座標に変換して移動方向を計算
        // ワールド座標に変換することで、カメラの向きに関係なくプレイヤーが移動できるようになる
        Vector3 moveDirection = transform.TransformDirection(new Vector3(horizontal, 0, vertical) * moveSpeed);

        // 重力を加算
        _velocity.y += gravityScale * Time.deltaTime;

        // 移動と重力をキャラクターコントローラーで処理
        _characterController.Move((moveDirection + _velocity) * Time.deltaTime);
    }
}
