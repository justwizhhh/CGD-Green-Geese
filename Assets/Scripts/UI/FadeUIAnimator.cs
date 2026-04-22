using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class FadeUIAnimator : MonoBehaviour
{
    public bool ForceFadeIn;
    public float ForceAnimDelay;

    [HideInInspector] public bool is_fading;
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        if (ForceFadeIn)
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(PlayFadeInAnimation());
    }

    public void PlayFadeOutAnimation(UnityAction action)
    {
        if (!is_fading)
            StartCoroutine(FadeAnimTimer(action));
    }

    public IEnumerator PlayFadeInAnimation()
    {
        is_fading = true;
        yield return new WaitForSeconds(ForceAnimDelay);

        animator = GetComponent<Animator>();
        animator.SetTrigger("FadeIn");
        animator.Update(Time.deltaTime);
    }

    private IEnumerator FadeAnimTimer(UnityAction action)
    {
        animator.SetTrigger("FadeOut");
        animator.Update(Time.deltaTime);
        is_fading = true;
        yield return new WaitForSeconds(animator.GetCurrentAnimatorClipInfo(0)[0].clip.length);
        action.DynamicInvoke();
    }

    public void ResetIsFading()
    {
        is_fading = false;
    }
}
