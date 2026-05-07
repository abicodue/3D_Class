using UnityEngine;

public class TargetController : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 3f;
    
    private Transform target;

    public void SetTarget(Transform target)
    {
        this.target = target;
    }

    private void Move()
    {
        Vector3 direction = target.position - this.transform.position;
        direction.Normalize();

        this.transform.position += direction * moveSpeed * Time.deltaTime;
    }

    private void Update()
    {
        Move();
    }

    public void Hit()
    {
        gameObject.SetActive(false);
    }

}
