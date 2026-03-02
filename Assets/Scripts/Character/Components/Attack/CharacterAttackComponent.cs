using UnityEngine;

public class CharacterAttackComponent : IAttackComponent
{
    private Transform characterTransform;
    private float lockDamageTime;

    public float Damage => 5f;

    public void Initialize(Character character)
    {
        characterTransform = character.CharacterData.CharacterTransform;
    }

    public void MakeDamage(Character target)
    {
        if (target == null) return;
        if (!target.LiveComponent.IsAlive) return;

        if (Vector3.Distance(characterTransform.position,
                             target.transform.position) > 3f)
            return;

        if (lockDamageTime > 0)
        {
            lockDamageTime -= Time.deltaTime;
            return;
        }

        target.LiveComponent.GetDamage(Damage);
        lockDamageTime = 1f;

        Debug.Log("Attack triggered");
    }
}
