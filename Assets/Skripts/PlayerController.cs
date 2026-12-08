using UnityEngine;


public class PlayerController : MonoBehaviour
{
    [SerializeField] private ControlType controlType;
    [SerializeField] private DataContainer dataContainer;
    [SerializeField] private bool isAnimation;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator animator;
    [SerializeField] private SoundManager saundsManager;
    [SerializeField] private AudioClip HitSaunds;
    [SerializeField] private SettingsData setingsData;
    [SerializeField] private Joystick joystic;
    [SerializeField] private Joystick joystic2;

    private Vector2 MovVector;
    private AudioSource audioSource => GetComponent<AudioSource>();

    public enum ControlType { PC,Android}

    //Тип управления (ПК/Android) — только для чтения.
    public ControlType Control => controlType;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        saundsManager = FindFirstObjectByType<SoundManager>();
        if (controlType == ControlType.PC)
        {
            joystic.gameObject.SetActive(false);
            joystic2.gameObject.SetActive(false);
        }
    }
    void Update()
    {
        if (controlType == ControlType.PC)
        {
            MovVector.x = Input.GetAxisRaw("Horizontal");
            MovVector.y = Input.GetAxisRaw("Vertical");
        }
        else if (controlType == ControlType.Android)
        {
            MovVector.x = joystic.Horizontal;
            MovVector.y = joystic.Vertical;
        }

        if (isAnimation)
        {
            if (MovVector != Vector2.zero)
            {
                animator.SetFloat("Horizontal", MovVector.x);
                PlayFootstepSoundDelayed();
            }
            else
            {
                audioSource.Stop();
            }
            animator.SetFloat("Sped", MovVector.sqrMagnitude);
        }
    }
    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + MovVector * dataContainer.selektedCharacter.stats.sped * Time.deltaTime);
    }
    void PlayFootstepSoundDelayed()
    {
        if (audioSource.isPlaying) return;
        saundsManager.PlaySaund(HitSaunds, audioSource, setingsData.saundsValume * 0.3f);
    }
    
    public void SetAnimate(GameObject animObgect)
    {
        animator = animObgect.GetComponent<Animator>();
    }
}
