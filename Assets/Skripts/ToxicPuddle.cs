using System.Collections;
using UnityEngine;

public class ToxicPuddle : MonoBehaviour
{
    [SerializeField] private float ToxicPuddelLifTime;
    [SerializeField] private int Damag;
    [SerializeField] private Animator animator;
    [SerializeField] private float DestroyTime;
    [SerializeField] private Character character;
    [SerializeField] private float DamaInTame;
    private bool playerInsid;
    private bool isDestroying;
    private float time;
    public void Awake()
    {
        animator = GetComponent<Animator>();
        character = FindFirstObjectByType<Character>();
    }
    public void Update()
    {
        if (isDestroying) { return; }

        ToxicPuddelLifTime -= Time.deltaTime;
        if (ToxicPuddelLifTime <= 0)
        {
            isDestroying = true;
            StartCoroutine(toxicAnim());
            return;
        }
        if (playerInsid)
        {
            time -= Time.deltaTime;
            if (time <= 0)
            {
                character.TakeDamage(Damag);
                time = DamaInTame;
            }
        }
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInsid = true;
        }
    }
    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInsid = false;
        }
    }
    private IEnumerator toxicAnim()
    {
        animator.SetTrigger("ToxucUnspawn");
        yield return new WaitForSeconds(DestroyTime);
        Destroy(gameObject);
    }
}
