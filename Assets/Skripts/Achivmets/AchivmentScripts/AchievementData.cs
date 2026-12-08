using UnityEngine;


public enum UnlockType
{
    Upgrade,
    World,
    Weapon,
    Character,
}
public enum Icon
{
    Not,
    Yes
}
public enum AchievementType
{
    Kills,
    LifeTime
}
public enum WorldType
{
    Forest,
    Beach,
    AnyWorld
}
public enum WeaponType
{
    Gun,
    AWP,
    Shotgun,
    AnyGun
}
public enum CharacterType
{
    AnyCharacter,
    Bandit,
    FireMachine
}

[System.Serializable]
public class AchievementState
{
    public bool IsDone;

    public AchievementState(bool isDone) 
    {
        IsDone = isDone;
    }
}


[CreateAssetMenu]
public class AchievementData : ScriptableObject
{
    public string achivmentNumber;
    public UnlockType unlocType;
    public AchievementType achiwmentType;
    public WorldType worldType;
    public WeaponType weponType;
    public CharacterType characterType;
    public AchievementState isDone;
    public string achivmentDiscription;

    public int zombiKils = 100;
    public int lifeTymeMin;

    public UpgradeData whatInUbgreat;
    public UpgradeData abgreatsIn;
    public int weponButtonNumber;
    public Sprite achivmentAnimsprite;
}
