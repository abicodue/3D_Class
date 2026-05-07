using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    [SerializeField]
    private SimpleObjectPool pool;
    [SerializeField]
    private float spawnCool = 1f;
    [SerializeField]
    private float spawnRadius = 10f;
    [SerializeField]
    private TurretController turret;
    [SerializeField]
    private YawPivot yawPivot;
    [SerializeField]
    private PitchPivot pitchPivot;
    [SerializeField]
    private Transform targetRoot;

    private float lastSpawnTime = -999f;

    private void SpawnTarget()
    {
        if (Time.time < lastSpawnTime + spawnCool)
        {
            return;
        }

        lastSpawnTime = Time.time;
        GameObject target = pool.GetObject();

        Vector3 randomDirection = Random.onUnitSphere;
        randomDirection.y = 0f;
        randomDirection.Normalize();

        Vector3 spawnPosition = this.transform.position + randomDirection * spawnRadius;

        target.transform.position = spawnPosition;

        TargetController targetController = target.GetComponent<TargetController>();
        targetController.SetTarget(targetRoot);

        turret.SetTarget(target.transform);
        yawPivot.SetTarget(target.transform);
        pitchPivot.SetTarget(target.transform);


    }

    private void Update()
    {
        SpawnTarget();
    }

}
