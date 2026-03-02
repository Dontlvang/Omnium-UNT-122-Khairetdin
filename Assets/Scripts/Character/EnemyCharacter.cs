using UnityEngine;

public class EnemyCharacter : Character
{
    [SerializeField] private AiState aiState = AiState.MoveToTarget;
    [SerializeField] private float attackDistance = 3f;

    public override Character CharacterTarget => GameManager.Instance.CharacterFactory.Player;

    public override void Initialize()
    {
        LiveComponent = new EnemyLiveComponent();
        AttackComponent = new CharacterAttackComponent();

        base.Initialize();

        LiveComponent.Initialize(this);
        AttackComponent.Initialize(this);
    }

    public override void Update()
    {
        if (CharacterTarget == null) return;
        if (CharacterTarget.LiveComponent == null || !CharacterTarget.LiveComponent.IsAlive) return;

        float dist = Vector3.Distance(CharacterData.CharacterTransform.position,
                                      CharacterTarget.transform.position);

        aiState = (dist <= attackDistance) ? AiState.Attack : AiState.MoveToTarget;

        switch (aiState)
        {
            case AiState.MoveToTarget:
                Move();
                break;

            case AiState.Attack:
                AttackComponent.MakeDamage(CharacterTarget);
                break;
        }
    }

    private void Move()
    {
        Vector3 direction = CharacterTarget.transform.position - CharacterData.CharacterTransform.position;
        direction.y = 0f;
        direction = direction.normalized;

        MovableComponent.Move(direction);
        MovableComponent.Rotation(direction);
    }
}