
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Character Target; // Игрок
    public AiState CurrentState = AiState.MoveToTarget;
    public float attackDistance = 3f;
    public float moveSpeed = 2f;

    private CharacterAttackComponent attackComponent;
    private ICharacterInput input; // интерфейс ввода

    private void Start()
    {
        attackComponent = new CharacterAttackComponent();
        attackComponent.Initialize(GetComponent<Character>());


        // Берем компонент ввода AIInput
        input = GetComponent<ICharacterInput>();
        if (input == null)
            Debug.LogWarning("AIInput не найден на враге!");
    }

    private void Update()
    {
        if (Target == null || !Target.LiveComponent.IsAlive)
            return;

        float distance = Vector3.Distance(transform.position, Target.transform.position);

        switch (CurrentState)
        {
            case AiState.MoveToTarget:
                MoveTowardsTarget();
                if (input != null && input.Attack)
                    CurrentState = AiState.Attack;
                break;

            case AiState.Attack:
                if (input != null && input.Attack)
                {
                    attackComponent.MakeDamage(Target);
                }
                else
                {
                    CurrentState = AiState.MoveToTarget;
                }
                break;
        }
    }

    private void MoveTowardsTarget()
    {
        Vector3 direction = (Target.transform.position - transform.position).normalized;
        transform.position += direction * moveSpeed * Time.deltaTime;

        if (direction != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(direction);
    }
}
