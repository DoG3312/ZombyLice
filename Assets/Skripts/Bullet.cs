using UnityEngine;


public enum BulletEffect
{
    NormalBullet,
    RicochetBullet,
    PiercingBullet
}
public class Bullet : MonoBehaviour
{
    [SerializeField] private BulletEffect Efect;
    [SerializeField] private float sped = 1f;
    [SerializeField] private int DestroiTime;
    [SerializeField] private int BuletDamag;
    [SerializeField] private int recoshetNumber = 0;

    private Rigidbody2D rb;
    private Transform target;

    public void SetBulletStats(BulletEffect effect, int damage, int ricochets)
    {
        Efect = effect;
        BuletDamag = damage;
        recoshetNumber = ricochets;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.right * sped;
        Invoke(nameof(DestroyByTime), DestroiTime);
    }

    void Update()
    {
        if (target != null)
        {
            Vector2 direction = (target.position - transform.position).normalized;
            rb.linearVelocity = direction * sped;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            IDamageable damageable = collision.GetComponent<IDamageable>();
            if (damageable == null) { return; }
            damageable.TakeDamage(BuletDamag);

            switch (Efect)
            {
                case BulletEffect.NormalBullet:
                    Destroy(gameObject);
                    break;
                case BulletEffect.RicochetBullet:
                    recoshetNumber--;
                    if (recoshetNumber == 0)
                    {
                        Destroy(gameObject);
                    }
                    float minDistance = Mathf.Infinity;

                    foreach (GameObject obj in GameObject.FindGameObjectsWithTag("Enemy"))
                    {
                        if (obj.transform != collision.transform)
                        {
                            float distance = Vector2.Distance(transform.position, obj.transform.position);
                            if (distance < minDistance)
                            {
                                minDistance = distance;
                                target = obj.transform;
                            }
                        }
                    }

                    if (target != null)
                    {
                        Vector2 direction = (target.position - transform.position).normalized;
                        rb.linearVelocity = direction * sped;
                        transform.rotation = Quaternion.AngleAxis(rb.rotation, direction);
                    }

                    break;
                case BulletEffect.PiercingBullet:

                    break;
            }
        }
    }
    void DestroyByTime()
    {
        Destroy(gameObject);
    }
    
}
