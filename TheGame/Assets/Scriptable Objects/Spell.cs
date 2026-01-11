using UnityEngine;

[CreateAssetMenu(fileName = "Spell", menuName = "Scriptable Objects/Spell")]
public class Spell : ScriptableObject
{

    public enum KeyWord
    {
        None,
        Igni,
        Crya,
        Luma,
        Vira,
    }

    public enum SpellType
    {
        Projectile,
        Grapple,
        ForceOnSelf,
        ForceOnOthers,
        EntitySpawn
    }
        
    [Header("General")]
    public string displayName;
    [Min(0f)]
    public float cooldown;
    public float manaCost;
    public KeyWord[] incantation = new KeyWord[8];

    [Header("Spell Context")]
    public SpellType type;
    public SpellContext spellContext;

}
