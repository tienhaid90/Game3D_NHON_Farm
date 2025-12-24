using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class HouseInteractable : MonoBehaviour, IInteractable
{
    public UnityAction<IInteractable> OnInteractableComplete { get ; set; }

    public bool KeepInteraction => false;

    public GameObject transiton;

    public Animator animatorTransition;

    private void Start()
    {
        animatorTransition = transiton.GetComponent<Animator>();
    }
    public void EndInteraction()
    {
    }

    public void Interact(Interactor interactor, out bool interactSuccessful)
    {
        if (TimeManager.Instance.currentTime <= TimeManager.Instance.dayStartTime * 60 * 60f
            || TimeManager.Instance.currentTime >= TimeManager.Instance.nightStartTime * 60 * 60f)
        {
            TimeManager.Instance.SleepUntilMorning();
            StartCoroutine(TransitionScene());

            Debug.Log("Đã qua ngày mới sau khi ngủ!");
        }
        else Debug.Log("Chỉ có thể ngủ vào ban đêm!");
        
        interactSuccessful = true;
    }

    IEnumerator TransitionScene()
    {
        Debug.Log("Transitioning Scene...");
        animatorTransition.SetBool("IsBlack", false);

        yield return new WaitForSeconds(1.5f);

        animatorTransition.SetBool("IsBlack", true);
    }
}
