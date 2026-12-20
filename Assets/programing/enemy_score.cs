using UnityEngine;

public class enemy_score : MonoBehaviour
{
    public enum EnemyKind
    {
        Fighter,
        Elite,
        Boss
    }

    [Header("인스펙터 점수 설정")]
    public EnemyKind enemyKind = EnemyKind.Fighter;

    public int fighterScore = 100;
    public int eliteScore = 300;
    public int bossScore = 1000;

    public virtual int GetKillScore()
    {
        switch (enemyKind)
        {
            case EnemyKind.Elite:
                return eliteScore;
            case EnemyKind.Boss:
                return bossScore;
            default:
                return fighterScore;
        }
    }
}