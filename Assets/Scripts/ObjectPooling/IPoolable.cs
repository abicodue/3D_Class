//인터페이스 여부로 -> Pool 사용하는 객체인가 
// + 인터페이스 가지고 있음면 -> 객체가 pool 사용가능하도록 
public interface IPoolable
{
    //대여
    void OnSpawnFromPool();
    //반납
    void OnReturnPool();
}
