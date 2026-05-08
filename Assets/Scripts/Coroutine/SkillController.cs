using System.Collections;
using UnityEngine;

public class SkillController : MonoBehaviour
{
    private static readonly float coolTime = 2.0f;

    private bool canUseSkill = true;

    private void Update()
    {
        if (Input.anyKey)
        {
            TryUseSkill();
        }
    }

    // 습관 -> StartCoroutine을 함수로 캡슐화하자!
    private void TryUseSkill()
    {
        if (!canUseSkill)
        {
            Debug.Log("on CD");
            return;
        }        

        Debug.Log("used skill");
        StartCoroutine(SkillRoutine());
    }

    private IEnumerator SkillRoutine()
    {
        canUseSkill = false;

        // 스킬 내용
        // 총알 생성
        // 0.1초 기다리고
        // 후딜레이모션 동작
        // 이펙트 생성
        // 소리나오고

        yield return new WaitForSeconds(coolTime);

        canUseSkill = true;
        Debug.Log("can use skill");
    }
}
