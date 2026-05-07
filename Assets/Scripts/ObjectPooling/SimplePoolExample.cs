using UnityEngine;

// API 네임스페이스
using UnityEngine.Pool;

public class SimplePoolExample : MonoBehaviour
{
    //ObjectPool< > --> <T> 사용하는 데이터 타입
    // ObjectPool<GameObject>
    // The pool holds plain GameObjects (you can swap this for any component type).
    private ObjectPool<GameObject> pool;

    //생성할 객체 프리팹
    public GameObject prefab;

    private int myMaxSize = 100;

    private int MydefaultCapacity = 10;

    // pool 을 초기화 
    void Awake()
    {
        /*// 생성자 - 초기화
        // Create a pool with the four core callbacks.

        //  createFunc 아이템 생성하기
        // actionOnGet 대여하기
        // actionOnRelease 반납
        // actionOnDestroy 삭제되면
        //defaultCapacity 기본 최대 용량
        //  maxSize 부족해서, 증가한다면 몇개까지 증가될껀디 ~ */
        pool = new ObjectPool<GameObject>(
            createFunc: CreateItem,
            actionOnGet: OnGet,
            actionOnRelease: OnRelease,
            actionOnDestroy: OnDestroyItem,
            collectionCheck: true, // helps catch double-release mistakes
            defaultCapacity: MydefaultCapacity,
            maxSize: myMaxSize
        );
    }


    void Update()
    {
        // Press Space to spawn one pooled object for 1 second.
        if (Input.GetKeyDown(KeyCode.Space))
        {
            GameObject gameObject = pool.Get();
            gameObject.transform.position = Random.insideUnitSphere * 5f;

            // Return it to the pool after a short delay.
            StartCoroutine(ReturnAfter(gameObject, 1f));
        }
    }

    // Creates a new pooled GameObject the first time (and whenever the pool needs more).
    private GameObject CreateItem()
    {
        //GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
        //생성해두고
        GameObject gameObject = Instantiate(prefab); //비활성화하고
        gameObject.SetActive(false);
        //enque pool 넣기  (x)
        return gameObject;
    }

    // Called when an item is taken from the pool.
    private void OnGet(GameObject gameObject)
    {
        //대여하기 -꺼내쓰기 
        // SetActive - true 로 켜주기
        // deque 안해도 됨 
        gameObject.SetActive(true);
    }

    // Called when an item is returned to the pool.
    private void OnRelease(GameObject gameObject)
    {
        // 반납하기
        // 삭제 X -->  꺼주기 
        // enqueue XXX - 내부적으로 됨 
        gameObject.SetActive(false);
    }

    // Called when the pool decides to destroy an item (e.g., above max size).
    private void OnDestroyItem(GameObject gameObject)
    {
        //maxsize를 넘을시, 삭제 할때
        Destroy(gameObject);
    }

    private System.Collections.IEnumerator ReturnAfter(GameObject gameObject, float seconds)
    {
        yield return new WaitForSeconds(seconds);
        // Give it back to the pool.
        pool.Release(gameObject);
    }
}

