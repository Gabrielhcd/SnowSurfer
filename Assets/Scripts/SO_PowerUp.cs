using UnityEngine;

[CreateAssetMenu(fileName = "SO_PowerUp", menuName = "SO_PowerUp")]
public class SO_PowerUp : ScriptableObject
{
    [SerializeField] string powerUpType;
    [SerializeField] float valueChange;
    [SerializeField] float effectDuration;

    public string GetPowerUpType() {return powerUpType; }
    public float GetValueChange() {return valueChange; }
    public float GetEffectDuration() {return effectDuration; }
}
