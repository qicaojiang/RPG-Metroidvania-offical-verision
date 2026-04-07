
using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    private EntityFX fx;

    [Header("Major stats")]
    public Stat strength;        //力量   每一点增长1攻击和1%暴伤倍率
    public Stat agility;         //敏捷   每一点增长1%闪避和1%暴击率
    public Stat intelligence;    //智慧   每一点增长1法术伤害和3法抗
    public Stat vitality;        //体质   每一点增长3或5点生命值

    [Header("Offensive stats")]
    public Stat damage;
    public Stat critChance;      //暴击率
    public Stat critPower;           //爆伤   默认150%

    [Header("Defensive stats")]
    public Stat maxHealth;
    public Stat evasion;
    public Stat armor;           //护甲
    public Stat magicResistance;

    [Header("Magic stats")]
    public Stat fireDamage;      //火焰
    public Stat iceDamage;       //冰
    public Stat lightningDamage; //电

    public bool isIgnited;       //燃烧状态  持续扣血
    public bool isChilled;       //冰冻状态  减速，降低20%护甲
    public bool isShocked;       //麻痹状态  降低命中率 在此状态下触发闪电

    [SerializeField] private float ailmentDuration;
    private float ignitedTimer;                  //状态持续时间计时器
    private float chilledTimer;
    private float shockedTimer;

    private float igniteDamageCooldown = .3f;
    private float igniteDamageTimer;              //燃烧伤害间隔计时器
    private int igniteDamage;

    [SerializeField] private GameObject shockStrikePrefab;
    private int shockDamage;

    public int currentHealth;

    public System.Action OnHealthChanged;
    protected bool isDead;

    protected virtual void Start()
    {
        critPower.SetDefaultValue(150);
        currentHealth = GetMaxHealthValue();

        fx = GetComponent<EntityFX>();
    }

    protected virtual void Update()
    {
        ignitedTimer -= Time.deltaTime;
        chilledTimer -= Time.deltaTime;
        shockedTimer -= Time.deltaTime;

        igniteDamageTimer -= Time.deltaTime;

        if (ignitedTimer < 0)
            isIgnited = false;
        if (chilledTimer < 0)
            isChilled = false;
        if (shockedTimer < 0)
            isShocked = false;

        if(isIgnited)
            ApplyIgniteDamage();

    }

    

    public virtual void DoDamage(CharacterStats _targetStats)
    {
        if (TargetCanAvoidAttack(_targetStats))
            return;

        int totalDamage = damage.GetValue() + strength.GetValue();

        if (CanCrit())
        {
            totalDamage = CaculateCriticalDamage(totalDamage);
        }
            

        totalDamage = CheckTargetArmor(_targetStats, totalDamage);

        _targetStats.TakeDamage(totalDamage);
        //Debug.Log("物理伤害 " + totalDamage);                                                       //调试
    }


    #region Magical damage and ailments                         

    public virtual void DoMagicalDamage(CharacterStats _targetStats)
    {
        int _fireDamage = fireDamage.GetValue();
        int _iceDamage = iceDamage.GetValue();
        int _lightDamage = lightningDamage.GetValue();

        int totalMagicalDamage = _fireDamage + _iceDamage + _lightDamage + intelligence.GetValue();
        totalMagicalDamage -= CheckTargetResistance(_targetStats);
        totalMagicalDamage = Mathf.Clamp(totalMagicalDamage, 0, int.MaxValue);

        _targetStats.TakeDamage(totalMagicalDamage);
        //Debug.Log("法术伤害 " + totalMagicalDamage);                                                   //调试

        if (Mathf.Max(_fireDamage, _iceDamage, _lightDamage) <= 0)
            return;
        AttempyToApplyAilments(_targetStats, _fireDamage, _iceDamage, _lightDamage);
        
    }

    private void AttempyToApplyAilments(CharacterStats _targetStats, int _fireDamage, int _iceDamage, int _lightDamage)
    {
        bool canApplyIngit = _fireDamage > _iceDamage && _fireDamage > _lightDamage;
        bool canApplyChill = _iceDamage > _fireDamage && _iceDamage > _lightDamage;
        bool canApplyShock = _lightDamage > _fireDamage && _lightDamage > _iceDamage;


        while (!canApplyIngit && !canApplyChill && !canApplyShock)
        {
            if (Random.value < .25f && _fireDamage > 0)
            {
                canApplyIngit = true;
                Debug.Log("施加 燃烧");
                _targetStats.ApplyAilments(canApplyIngit, canApplyChill, canApplyShock);
                return;
            }
            if (Random.value < .33f && _iceDamage > 0)
            {
                canApplyChill = true;
                Debug.Log("施加 冻结");
                _targetStats.ApplyAilments(canApplyIngit, canApplyChill, canApplyShock);
                return;
            }
            if (Random.value < .5f && _lightDamage > 0)
            {
                canApplyShock = true;
                Debug.Log("施加 麻痹");
                _targetStats.ApplyAilments(canApplyIngit, canApplyChill, canApplyShock);
                return;
            }

        }

        if (canApplyIngit)
            _targetStats.SetupIngiteDamage(Mathf.FloorToInt(_fireDamage * .2f));
        if (canApplyChill)
            _targetStats.SetupShockDamage(Mathf.FloorToInt(_lightDamage * .1f));

        _targetStats.ApplyAilments(canApplyIngit, canApplyChill, canApplyShock);
       
    }

    public void ApplyAilments(bool _ignite,bool _chill,bool _shock)
    {
        bool canApplyIgnite = !isIgnited && !isChilled && !isShocked;
        bool canApplyChill = !isIgnited && !isChilled && !isShocked;
        bool canApplyShock = !isIgnited && !isChilled;
            

        if(_ignite && canApplyIgnite)
        {
            ignitedTimer = ailmentDuration;
            isIgnited = _ignite;

            fx.IgniteFXFor(ailmentDuration);
        }
        if (_chill && canApplyChill)
        {
            chilledTimer = ailmentDuration;
            isChilled = _chill;

            float slowPercentage = .2f;                                                                    //缓速
            GetComponent<Entity>().SlowEntityBy(slowPercentage, ailmentDuration);          

            fx.ChillFXFor(ailmentDuration);
        }
        if (_shock && canApplyShock)
        {
            if (!isShocked)
            {
                ApplyShock(_shock);
            }
            else
            {
                //触发闪电

                if (GetComponent<Player>() != null)
                    return;

                HitNearestTargetWithShockStrike();

            }
        }
        
    }

    public void ApplyShock(bool _shock)
    {

        if(isShocked)
            return;

        shockedTimer = ailmentDuration;
        isShocked = _shock;

        fx.ShockFXFor(ailmentDuration);
    }

    private void HitNearestTargetWithShockStrike()
    {
        Collider2D[] collider = Physics2D.OverlapCircleAll(transform.position, 25);

        float closestDistance = Mathf.Infinity;
        Transform closestEnemy = null;

        foreach (var hit in collider)
        {
            if (hit.GetComponent<Enemy>() != null && Vector2.Distance(transform.position, hit.transform.position) > 1)
            {
                float distanceToEnemy = Vector2.Distance(transform.position, hit.transform.position);

                if (distanceToEnemy < closestDistance)
                {
                    closestDistance = distanceToEnemy;
                    closestEnemy = hit.transform;
                }
            }
            if (closestEnemy == null)
                closestEnemy = hit.transform;
        }

        if (closestEnemy != null)
        {
            GameObject newShockStrike = Instantiate(shockStrikePrefab, transform.position, Quaternion.identity);

            newShockStrike.GetComponent<ShockStrike_Controller>().Setup(shockDamage, closestEnemy.GetComponent<CharacterStats>());
        }
    }

    private void ApplyIgniteDamage()
    {
        if (igniteDamageTimer < 0 )
        {
            //Debug.Log("造成燃烧伤害" + igniteDamage);                          //调试
            DecreaseHealthBy(igniteDamage);
            if (currentHealth < 0  && !isDead)
                Die();

            igniteDamageTimer = igniteDamageCooldown;
        }
    }

    public void SetupIngiteDamage(int _damage) => igniteDamage = _damage;
    public void SetupShockDamage(int _damage) => shockDamage = _damage;

    #endregion

    public virtual void TakeDamage(int _damage)
    {
        DecreaseHealthBy(_damage);

        //Debug.Log(_damage);

        if (currentHealth <= 0 && !isDead)
            Die();
    }

    protected virtual void DecreaseHealthBy(int _damage)
    {
        currentHealth -= _damage;

        if(OnHealthChanged != null)
            OnHealthChanged();
    }

    protected virtual void Die()
    {
        isDead = true;
    }

    #region Stat calculations                             

    private int CheckTargetArmor(CharacterStats _targetStats, int totalDamage)
    {
        if (isChilled)
            totalDamage -= Mathf.FloorToInt(_targetStats.armor.GetValue() * .8f);
        else
            totalDamage -= _targetStats.armor.GetValue();

        totalDamage = Mathf.Clamp(totalDamage, 0, int.MaxValue);
        return totalDamage;
    }
    private int CheckTargetResistance(CharacterStats _targetStats)
    {
        int totalMagicalResistance = _targetStats.magicResistance.GetValue() + (_targetStats.intelligence.GetValue() * 3);
        totalMagicalResistance = Mathf.Clamp(totalMagicalResistance, 0, int.MaxValue);
        return totalMagicalResistance;
    }
    private bool TargetCanAvoidAttack(CharacterStats _targetStats)
    {
        int totalEvasion = _targetStats.evasion.GetValue() + _targetStats.agility.GetValue();

        if (isShocked)
            totalEvasion += 20;

        if (Random.Range(0, 100) < totalEvasion)
        {
            return true;
        }
        return false;
    }

    private bool CanCrit()
    {
        int totalCritChance = critChance.GetValue() + agility.GetValue();
        if(Random.Range(0, 100) <= totalCritChance)
        {
            return true;
        }
            return false;
       
    }

    private int CaculateCriticalDamage(int _damage)
    {
        float totalCritPower = (critPower.GetValue() + strength.GetValue()) * .01f;
        float critDamage = _damage * totalCritPower;
        return Mathf.FloorToInt(critDamage);
    }

    public int GetMaxHealthValue()
    {
        return maxHealth.GetValue() + vitality.GetValue() * 5;
    }
    #endregion                                             
}
