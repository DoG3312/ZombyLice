using System.Collections;
using UnityEngine;


public abstract class EnemyBase : DamageableBase
{
    public EnemyStats enemyStats;
    public PlayerController player;
    public KillCounter killChetchic;
    public float startStopTime;
    public float zombiAtackStan;
    public Animator animator;
    public LevelSystem levl;
    public SoundManager saundsManager;
    public AudioClip HitSaunds;
    public SettingsData setingsData;

    private float stopTime;
    private float sped;
    private float tymer;
    private bool zombiAtac = false;
    private AudioSource audioSource => GetComponent<AudioSource>();

    [SerializeField] protected GameObject textur;
    [SerializeField] protected GameObject TextMasej;
    [SerializeField] protected GameObject ZombiParticl;

    // Цель для атаки — любой объект, умеющий получать урон (игрок, другой враг и т.п.).
    // Интерфейсы нельзя сериализовать, поэтому поле заполняется в рантайме.
    protected IDamageable targetDamageable;

    protected virtual void Start()
    {
        sped = enemyStats.normalSped;
        SetMaxHealth(enemyStats.Hels);
    }

    protected override void Awake()
    {
        base.Awake();
        saundsManager = FindFirstObjectByType<SoundManager>();
        levl = FindAnyObjectByType<LevelSystem>();
        killChetchic = FindFirstObjectByType<KillCounter>();
        animator = textur != null ? textur.GetComponent<Animator>() : GetComponent<Animator>();
        player = FindFirstObjectByType<PlayerController>();
    }

    private void FixedUpdate()
    {
        animator.SetFloat("Speed", sped);

        // Поворачиваем спрайт в сторону игрока
        Vector3 localSkale = Vector3.one;
        if (player.transform.position.x < transform.position.x)
        {
            localSkale.y = 1;
            localSkale.x = -1;
        }
        else
        {
            localSkale.y = 1;
            localSkale.x = 1;
        }
        transform.localScale = localSkale;

        // Двигаемся в сторону игрока
        transform.position = Vector2.MoveTowards(transform.position, player.transform.position, sped);

        if (zombiAtac)
        {
            tymer -= Time.deltaTime;
            if (tymer < 0)
            {
                sped = 0;
                StartCoroutine(AnimTime());
                tymer = 1;
            }
        }
    }

    public override void TakeDamage(int Damag)
    {
        if (IsDead || Damag <= 0) { return; }

        Instantiate(ZombiParticl, transform.position, Quaternion.Euler(0, 180, 0));
        ShowDamage(Damag.ToString());
        stopTime = startStopTime;
        saundsManager.PlaySaund(HitSaunds, audioSource, setingsData.saundsValume * 2f, destroyed: true);

        // Здоровье, смерть и вызов Die() берёт на себя DamageableBase.
        base.TakeDamage(Damag);
    }

    //Смерть: начисление опыта, счётчик убийств, эффект наследника и удаление
    protected override void Die()
    {
        levl.AddXP(enemyStats.EnemiXP);
        killChetchic.AddKills();
        OnDeath();
        Destroy(gameObject);
    }

    //Действие при смерти. Каждый тип врага реализует своё
    protected abstract void OnDeath();

    public void OnTriggerEnter2D(Collider2D zombiDamag)
    {
        if (zombiDamag.CompareTag("Bullet"))
        {
            sped /= 2;
            Invoke(nameof(ResetSpeed), stopTime);
        }

        if (zombiDamag.CompareTag("Player"))
        {
            targetDamageable = zombiDamag.GetComponent<IDamageable>();
            zombiAtac = true;
        }
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        zombiAtac = false;
    }

    private IEnumerator AnimTime()
    {
        animator.SetTrigger("ZombiAtak");
        yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);
        yield return new WaitForSeconds(zombiAtackStan);
        targetDamageable?.TakeDamage(enemyStats.ZombiDamage);
        ResetSpeed();
    }

    private void ResetSpeed()
    {
        sped = enemyStats.normalSped;
    }

    void ShowDamage(string text)
    {
        if (TextMasej)
        {
            GameObject prefab = Instantiate(TextMasej, transform.position, Quaternion.identity);
            prefab.GetComponentInChildren<TextMesh>().text = text;
        }
    }

    // Возвращаем зомби исходную скорость движения
    public void SetStats(EnemyStats enemyStats)
    {
        this.enemyStats = new EnemyStats(enemyStats);
        SetMaxHealth(this.enemyStats.Hels);
    }

    public void UpgradeStatsForProgress(float progres)
    {
        enemyStats.ApplyProgress(progres);
        SetMaxHealth(enemyStats.Hels);
    }
}
