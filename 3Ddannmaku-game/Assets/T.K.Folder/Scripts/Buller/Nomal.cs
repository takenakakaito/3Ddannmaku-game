using UnityEngine;

public class Nomal : MonoBehaviour
{
    [SerializeField] public GameObject Bullet;//プレハブのゲームオブジェクト
    [SerializeField] public float BulletSpeed=1f;//弾のスピード

    void Start()
    {
        
    }
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            //プレイヤーの体力処理を書く
            Destroy(Bullet);
        }
        else if(other.CompareTag("Wall"))
        {
            Destroy(Bullet);
        }
    }
}
