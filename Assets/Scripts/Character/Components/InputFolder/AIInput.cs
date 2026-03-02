using UnityEngine;

public class AIInput : MonoBehaviour, ICharacterInput
{
    private EnemyAI enemyAI;

    private void Awake()
    {
        enemyAI = GetComponent<EnemyAI>();
    }

    public float Horizontal => 0f; // NPC не управляется напрямую
    public float Vertical => 0f;
    public bool Jump => false;

    // Возвращает true, если враг близко к атаке
    public bool Attack => Vector3.Distance(enemyAI.transform.position, enemyAI.Target.transform.position) <= enemyAI.attackDistance;
}
