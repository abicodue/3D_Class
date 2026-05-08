using System.Collections;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField]
    private float projectileSpeed;
    [SerializeField]
    private float projectileLifeTime;
    [SerializeField]
    private float destroyEffectTime = 0.4f;

    private WaitForSeconds destroyWFS;
    private bool isDestroyed = false;

    public void Init(float speed, float lifeTime)
    {
        projectileSpeed = speed;
        projectileLifeTime = lifeTime;

        Destroy(gameObject, projectileLifeTime);
    }

    private void Start()
    {
        destroyWFS = new WaitForSeconds(destroyEffectTime);
    }

    private void Update()
    {
        if (isDestroyed)
        {
            return;
        }

        this.transform.position += this.transform.forward * projectileSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isDestroyed)
        {
            return;
        }
        
        TargetController target = other.GetComponent<TargetController>();

        if (target == null)
        {
            return;
        }
        
        target.Hit();
        StartCoroutine(DestroyCoroutine());
    }

    private IEnumerator DestroyCoroutine()
    {
        isDestroyed = true;

        transform.localScale *= 2f;

        yield return destroyWFS;

        Destroy(gameObject);
    }

}
