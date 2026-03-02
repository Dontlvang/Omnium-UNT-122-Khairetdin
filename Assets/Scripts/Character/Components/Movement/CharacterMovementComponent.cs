using UnityEngine;

public class CharacterMovementComponent : IMovable
{
    private Character character;
    private float speed;

    public float Speed
    {
        get => speed;
        set
        {
            if (value < 0) return;
            speed = value;
        }
    }

    public void Initialize(Character character)
    {
        this.character = character;
        Speed = character.CharacterData.DefaultSpeed;
    }

    public void Move(Vector3 direction)
    {
        var data = character.CharacterData;

        if (direction == Vector3.zero)
        {
            data.CharacterController.Move(Vector3.zero);
            return;
        }

        float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        Vector3 move = Quaternion.Euler(0, targetAngle, 0) * Vector3.forward;

        data.CharacterController.Move(move * Speed * Time.deltaTime);
    }

    public void Rotation(Vector3 direction)
    {
        if (direction == Vector3.zero) return;

        var data = character.CharacterData;

        float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;

        // простая ротация (можно сглаживать)
        data.CharacterTransform.rotation = Quaternion.Euler(0f, targetAngle, 0f);
    }
}
