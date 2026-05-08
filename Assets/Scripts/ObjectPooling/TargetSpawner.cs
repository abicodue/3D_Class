using System.Collections;
using System.Runtime.CompilerServices;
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
    [SerializeField]
    private Material tempMaterial;
    [SerializeField]
    private float effectTime = 0.4f;

    private WaitForSeconds waitForSeconds;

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
        targetController.SetTurretController(turret);

        turret.SetTarget(target.transform);
        yawPivot.SetTarget(target.transform);
        pitchPivot.SetTarget(target.transform);

        StartCoroutine(SpawnTargetRoutine(target));

    }

    private void Start()
    {
        waitForSeconds = new WaitForSeconds(effectTime);
    }

    private void Update()
    {
        SpawnTarget();
    }

    private IEnumerator SpawnTargetRoutine(GameObject target)
    {
        MeshRenderer meshRenderer = target.GetComponent<MeshRenderer>();

        Material originalMaterial = meshRenderer.material;
        meshRenderer.material = tempMaterial;

        yield return waitForSeconds;

        meshRenderer.material = originalMaterial;
    }

}
