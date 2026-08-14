using UnityEngine;

public class Nomal : MonoBehaviour
{
    [SerializeField] public GameObject Bullet;//プレハブのゲームオブジェクト
    [SerializeField] public float BulletSpeed=1f;//弾のスピード
    [SerializeField] public PlayerLife life;
    public int enemylife = 3;

    [SerializeField] public float Rate = 1f;
    private float FireTime =0f;


    void Start()
    {
       FireTime = Time.time;
    }
    void Update()
    {
        if (Time.time >= FireTime)
        {
            BallShot();
            FireTime = Time.time + Rate;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            life.Damage();
            Destroy(Bullet);
        }
        else if(other.CompareTag("Wall"))
        {
            Destroy(Bullet);
        }
    }
    void BallShot()
    {
        GameObject shot = Instantiate(Bullet, transform.position, Quaternion.identity);
        if(shot.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.linearVelocity = transform.forward * BulletSpeed;
        }
        Destroy(shot, 5f);
    }
    
}
