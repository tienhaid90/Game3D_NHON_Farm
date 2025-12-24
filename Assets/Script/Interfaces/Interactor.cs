using UnityEngine;
using UnityEngine.InputSystem;

public class Interactor : MonoBehaviour
{
    [Header("Interaction Settings")]
    public Transform interactionPoint;
    public float interactionRadius = 1f;
    public LayerMask interactionLayer;
    public Key interactKey = Key.E;
    public GameObject interactImage;

    [Header("References")]
    public HandItemController handItemController; // Dùng để biết người chơi đang cầm gì
    public HotbarController hotbarController;

    [Header("Debug")]
    public IInteractable currentTarget;
    public bool IsInteracting;

    private Collider[] collidersBuffer = new Collider[10]; // Giảm GC Alloc
    private int foundCount;

    public InventorySlot CurrentSelectedSlot => hotbarController?.CurrentSelectedSlot;

    private void Update()
    {
        DetectInteractable();
        HandleInteractionInput();
    }

    private void DetectInteractable()
    {
        foundCount = Physics.OverlapSphereNonAlloc(interactionPoint.position, interactionRadius, collidersBuffer, interactionLayer);

        float closestDistance = float.MaxValue;
        IInteractable closest = null;

        for (int i = 0; i < foundCount; i++)
        {
            var interactable = collidersBuffer[i].GetComponent<IInteractable>();
            if (interactable != null)
            {
                float distance = Vector3.Distance(interactionPoint.position, collidersBuffer[i].transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closest = interactable;
                }
            }
        }

        currentTarget = closest;

        if (closest != null) interactImage.SetActive(true);
        else interactImage.SetActive(false);

    }

    private void HandleInteractionInput()
    {
        if (Keyboard.current[interactKey].wasPressedThisFrame)
        {
            // Nếu đang tương tác và nhấn lại phím E → kết thúc
            if (IsInteracting)
            {
                EndInteraction();
                return;
            }

            // Nếu chưa tương tác → bắt đầu tương tác
            if (currentTarget != null)
            {
                StartInteraction(currentTarget);
            }
        }
    }

    private void StartInteraction(IInteractable interactable)
    {
        // Nếu có tay cầm item → truyền thêm dữ liệu item đang cầm
        interactable.Interact(this, out bool success);

        if (success)
        {
            if (interactable.KeepInteraction)
            {
                IsInteracting = true;
                currentTarget = interactable;
            }
            else
            {
                interactable.EndInteraction();
                IsInteracting = false;
                currentTarget = null;
            }
        }
        interactImage.SetActive(false);
    }

    private void EndInteraction()
    {
        if (currentTarget != null)
        {
            currentTarget.EndInteraction();
        }

        IsInteracting = false;
        interactImage.SetActive(true);
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(interactionPoint.position, interactionRadius);
    }
#endif
}
