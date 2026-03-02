using System.Collections.Generic;
using UnityEngine;

public class PlayerCharacter : Character, ICharacterInput
{
    public override Character CharacterTarget
    {
        get
        {
            Character target = null;
            float minDistance = float.MaxValue;

            List<Character> list = GameManager.Instance.CharacterFactory.ActiveCharacters;

            for (int i = 0; i < list.Count; i++)
            {
                Character ch = list[i];
                if (ch == null) continue;
                if (ch.CharacterType == CharacterType.Player) continue;
                if (ch.LiveComponent != null && !ch.LiveComponent.IsAlive) continue;

                float dist = Vector3.Distance(transform.position, ch.transform.position);
                if (dist < minDistance)
                {
                    minDistance = dist;
                    target = ch;
                }
            }

            return target;
        }
    }

    public override void Initialize()
    {
        LiveComponent = new PlayerLiveComponent();
        AttackComponent = new CharacterAttackComponent();

        base.Initialize(); // создаёт MovableComponent и т.п.

        LiveComponent.Initialize(this);
        AttackComponent.Initialize(this);
    }

    public override void Update()
    {
        Vector3 move = new Vector3(Horizontal, 0f, Vertical);
        if (move.sqrMagnitude > 1f) move.Normalize();

        MovableComponent.Move(move);

        Character target = CharacterTarget;

        // Поворот: если есть цель — смотрим на неё, иначе по движению
        if (target != null)
        {
            Vector3 look = target.transform.position - transform.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0.0001f)
                MovableComponent.Rotation(look.normalized);

            if (Attack)
                AttackComponent.MakeDamage(target);
        }
        else
        {
            if (move.sqrMagnitude > 0.0001f)
                MovableComponent.Rotation(move);
        }
    }

    public float Horizontal => Input.GetAxis("Horizontal");
    public float Vertical => Input.GetAxis("Vertical");
    public bool Jump => Input.GetButtonDown("Jump");
    public bool Attack => Input.GetButtonDown("Fire1");
}