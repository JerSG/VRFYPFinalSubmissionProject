using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class XRInteraction : MonoBehaviour
{
    [Header("Assign all interactors here")]
    public List<XRBaseInteractor> interactors = new List<XRBaseInteractor>();

    private XRBaseInteractor activeInteractor;

    void Update()
    {
        XRBaseInteractor chosen = null;

        // Check if any interactor is in use
        foreach (var interactor in interactors)
        {
            if (interactor == null) continue;

            if (interactor.hasHover || interactor.hasSelection)
            {
                chosen = interactor;
                break; // take the first one we find
            }
        }

        if (chosen != activeInteractor)
        {
            SetActiveInteractor(chosen);
        }
    }

    private void SetActiveInteractor(XRBaseInteractor chosen)
    {
        activeInteractor = chosen;

        foreach (var interactor in interactors)
        {
            if (interactor == null) continue;

            // Only keep the active interactor enabled
            interactor.enabled = (interactor == chosen || chosen == null);
        }
    }
}
