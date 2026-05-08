using System.Collections;
using UnityEngine;

public class TurretController : MonoBehaviour
{
    [SerializeField]
    private Transform muzzlePoint;
    [SerializeField]
    private Transform targetDrone;
    [SerializeField]
    private float fireAngleThreshold = 5f;    
    [SerializeField]
    private float fireInterval = 0.5f;
    [SerializeField]
    private float projectileSpeed = 50f;
    [SerializeField]
    private float projectileLifeTime = 3f;
    [SerializeField]
    private GameObject projectilePrefab;
    [SerializeField]
    private Transform pitchPivot;
    [SerializeField]
    private float recoilBackTime = 0.2f;
    [SerializeField]
    private float recoilReturnTime = 0.2f;
    [SerializeField]
    private float recoilDistance = 1.5f;

    private float lastFireTime= -999f;

    private bool IsMuzzlePointAligned()
    {        
        if (targetDrone == null)
        {
            return false;
        }
        
        Vector3 direction = targetDrone.position - muzzlePoint.position;
        float angle = Vector3.Angle(muzzlePoint.forward, direction);

        if (angle <= fireAngleThreshold)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void Fire()
    {
        if (!IsMuzzlePointAligned())
        {
            return;
        }

        if (Time.time < lastFireTime + fireInterval)
        {
            return;
        }

        lastFireTime = Time.time;

        GameObject newProjectile = Instantiate(projectilePrefab, muzzlePoint.position, muzzlePoint.rotation);

        Projectile projectile = newProjectile.GetComponent<Projectile>();
        if (projectile != null)
        {
            projectile.Init(projectileSpeed, projectileLifeTime);
        }

        StartCoroutine(FireRoutine());
    }

    private void Update()
    {
        Fire();
    }

    public void SetTarget(Transform target)
    {
        targetDrone = target;
    }

    public void ClearTarget(Transform target)
    {
        if (targetDrone == target)
        {
            targetDrone = null;
        }
    }

    private IEnumerator FireRoutine()
    {
        Vector3 start = pitchPivot.localPosition;
        Vector3 target = start;
        target.z -= recoilDistance;

        float elapsed = 0f;

        while (elapsed < recoilBackTime)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / recoilBackTime;
            pitchPivot.localPosition = Vector3.Lerp(start, target, t);

            yield return null;
        }

        pitchPivot.localPosition = target;

        elapsed = 0f;

        while (elapsed < recoilReturnTime)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / recoilReturnTime;
            pitchPivot.localPosition = Vector3.Lerp(target, start, t);

            yield return null;
        }

        pitchPivot.localPosition = start;
        
    } 
}
