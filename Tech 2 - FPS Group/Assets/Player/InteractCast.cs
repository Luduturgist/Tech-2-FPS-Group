using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InteractCast : MonoBehaviour
{
    [SerializeField] float distance = 2.2f;
    [SerializeField] LayerMask mask;
    [SerializeField] InputReader input;

    [Space]

    [SerializeField] TMP_Text interactPrompt;
    [SerializeField] Transform castSource;
    [SerializeField] Image interactionReticle;

    Interactable focus;

    private void OnEnable()
    {
        input.InteractEvent += TryInteract;
    }

    private void OnDisable()
    {
        input.InteractEvent -= TryInteract;
    }

    void Update()
    {
        RaycastHit hit;
        Interactable interact;

        if (!Physics.Raycast(castSource.position, castSource.forward, out hit, distance, mask, QueryTriggerInteraction.Collide))
        {
            CastFeedback(null);
            //Debug.Log("no hit");
            return;
        }

        if (!hit.collider.TryGetComponent<Interactable>(out interact))
        {
            if (hit.rigidbody == null || !hit.rigidbody.TryGetComponent<Interactable>(out interact))
            {
                CastFeedback(null);
                return;
            }
        }
        

        CastFeedback(interact);
    }

    private void CastFeedback(Interactable inter)
    {
        focus = inter;

        if (inter != null)
        {

            inter.Focus(this);
            if (inter.available)
            {
                interactPrompt.gameObject.SetActive(true);
                interactionReticle.gameObject.SetActive(true);
                interactionReticle.transform.position = CameraManager.GetScreenPos(inter.reticlePos.position);
                interactPrompt.text = inter.interactionText;
            }
            else if (inter.showDisabledText)
            {
                interactPrompt.gameObject.SetActive(true);
                interactionReticle.gameObject.SetActive(true);
                interactionReticle.transform.position = CameraManager.GetScreenPos(inter.reticlePos.position);
                interactPrompt.text = inter.disabledText;
            }
            else
            {
                interactPrompt.gameObject.SetActive(false);
                interactionReticle.gameObject.SetActive(false);
            }
        }
        else
        {
            interactPrompt.gameObject.SetActive(false);
            interactionReticle.gameObject.SetActive(false);
        }
    }

    public void TryInteract(bool value)
    {
        if (value && focus != null)
        {
            focus.Interact();   
        }
    }

    public void Unfocus()
    {
        CastFeedback(null);
    }
}
