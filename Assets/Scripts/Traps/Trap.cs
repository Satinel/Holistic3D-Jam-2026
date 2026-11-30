using UnityEngine;

public enum TrapPosition
{
    Floor,
    Wall,
    Ceiling,
}

public class Trap : MonoBehaviour
{
    public static readonly int TRIGGER_HASH = Animator.StringToHash("Trigger");
    public static readonly string ENEMY_TAG = "Enemy";
    public static readonly string TRAP_TAG = "Trap";

    public int SellPrice { get; protected set; } = 100;

    [field:SerializeField] public Renderer RangeRenderer { get; protected set; }
    [field:SerializeField] public GameObject HighlightModel { get; protected set; }
    [field:SerializeField] public float RechargeTime { get; protected set; } = 2.5f;
    [field:SerializeField] public float RagdollDuration { get; protected set; } = 4.5f;
    [field:SerializeField] public ForceMode ForceMode { get; protected set; } = ForceMode.Impulse;
    [SerializeField] protected Animator _animator;
    [SerializeField] protected AudioSource _audioSource;

    public int Damage { get; protected set; } = 5;
    protected TrapSocket _trapSocket;
    protected bool _hasSpawned, _audioIsPaused;

    protected virtual void Awake()
    {
        TimescaleManager.OnTimeScaleChanged += TimescaleManager_OnTimeScaleChanged;
        LevelManager.OnWaveStarted += LevelManager_OnWaveStarted;
    }

    protected virtual void OnDestroy()
    {
        TimescaleManager.OnTimeScaleChanged -= TimescaleManager_OnTimeScaleChanged;
        LevelManager.OnWaveStarted -= LevelManager_OnWaveStarted;
    }

    public void Initialize(int damage, int price, TrapSocket trapSocket)
    {
        Damage = damage;
        SellPrice = price;
        _trapSocket = trapSocket;
    }

    public void ForceSale()
    {
        if(_trapSocket)
        {
            _trapSocket.SellTrap();
        }
    }

    public virtual void SetHasSpawned(bool hasSpawned)
    {
        _hasSpawned = hasSpawned;
    }

    protected void TimescaleManager_OnTimeScaleChanged(float speed)
    {
        if(!_audioSource) { return; }

        if(speed == 0 && _audioSource.isPlaying)
        {
            _audioSource.Pause();
            _audioIsPaused = true;
        }
        else if(speed > 0 && _audioIsPaused)
        {
            _audioSource.UnPause();
            _audioIsPaused = false;
        }
    }

    protected virtual void LevelManager_OnWaveStarted(){}
    public virtual void HitEnemy(Enemy enemy){}
    public virtual void GetForceDirection(Vector3 direction){}
}
