using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class FadeUIAnimator : MonoBehaviour
{
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void PlayFadeOutAnimation(UnityAction action)
    {
        StartCoroutine(FadeAnimTimer(action));
    }

    public void PlayFadeInAnimation()
    {
        animator.SetTrigger("FadeIn");
        animator.Update(Time.deltaTime);
    }

    private IEnumerator FadeAnimTimer(UnityAction action)
    {
        animator.SetTrigger("FadeOut");
        animator.Update(Time.deltaTime);
        yield return new WaitForSeconds(animator.GetCurrentAnimatorClipInfo(0)[0].clip.length);
        action.DynamicInvoke();
    }
}
