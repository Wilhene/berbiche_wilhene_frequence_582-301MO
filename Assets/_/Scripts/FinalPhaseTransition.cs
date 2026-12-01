
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using System.Collections;

// Ce script gère la transition vers les 60 secondes finales.
public class FinalPhaseTransition : MonoBehaviour
{
    // Catégorie du cri dans l'Inspector.
    [Header("Cri de l'entité")]

    // AudioSource qui contient le cri du monstre.
    public AudioSource entityScream;

    // Catégorie du tremblement de caméra.
    [Header("Camera Shake")]

    // Événement qui déclenchera le tremblement de caméra.
    public UnityEvent onCameraShake;

    // Catégorie des lumières.
    [Header("Lumières à éteindre")]

    // Liste des lumières du sanctuaire, sauf la flashlight.
    public Light[] sanctuaryLights;

    // Catégorie du monstre.
    [Header("Entité")]

    // Référence vers le NPCFollower du monstre.
    public NPCFollower monsterFollower;

    // Catégorie des cachettes.
    [Header("Cachettes")]

    // Contient uniquement les interactions des cachettes.
    public GameObject[] hidingInteractions;

    // Catégorie du chronomètre.
    [Header("Timer final")]

    // Référence vers le script du compte à rebours existant.
    public FinalRitualTimer finalTimer;

    // Empêche de déclencher cette séquence plusieurs fois.
    private bool transitionStarted = false;

    // Fonction appelée par le CES après les trois sceaux.
    public void StartFinalSequence()
    {
        // Empêche de recommencer la transition.
        if (transitionStarted)
            return;

        // Mémorise que la transition a commencé.
        transitionStarted = true;

        // Démarre la séquence des effets.
        StartCoroutine(FinalSequence());
    }

    // Cette fonction déroule les effets dans le bon ordre.
    private IEnumerator FinalSequence()
    {
        // Joue le cri de l'entité.
        if (entityScream != null)
            entityScream.Play();

        // Déclenche l'événement de caméra shake.
        onCameraShake.Invoke();

        // Fait vaciller les lumières six fois.
        for (int i = 0; i < 6; i++)
        {
            // Éteint temporairement les lumières.
            SetSanctuaryLights(false);

            // Attend 0,12 seconde.
            yield return new WaitForSeconds(0.12f);

            // Rallume les lumières.
            SetSanctuaryLights(true);

            // Attend 0,12 seconde.
            yield return new WaitForSeconds(0.12f);
        }

        // Éteint définitivement les lumières du sanctuaire.
        SetSanctuaryLights(false);

        // Désactive l'éclairage ambiant venant de l'environnement.
        RenderSettings.ambientMode = AmbientMode.Flat;

        // Met la couleur de la lumière ambiante en noir.
        RenderSettings.ambientLight = Color.black;

        // Réduit les réflexions provenant du ciel.
        RenderSettings.reflectionIntensity = 0f;

        // Parcourt toutes les interactions de cachette.
        foreach (GameObject hidingInteraction in hidingInteractions)
        {
            // Vérifie que l'interaction existe.
            if (hidingInteraction != null)
            {
                // Empêche le joueur d'entrer dans cette cachette.
                hidingInteraction.SetActive(false);
            }
        }

        // Vérifie que le monstre possède son script de poursuite.
        if (monsterFollower != null)
        {
            // Active sa vitesse et sa détection finales.
            monsterFollower.ActivateFinalChase();
        }

        // Vérifie que le timer existe.
        if (finalTimer != null)
        {
            // Lance les 60 secondes de survie.
            finalTimer.StartRitual();
        }
        else
        {
            // Signale un problème si le timer est absent.
            Debug.LogError("FinalRitualTimer non assigné !");
        }

        // Confirme que la phase finale a commencé.
        Debug.Log("BLACKOUT ! PHASE FINALE ACTIVÉE !");
    }

    // Fonction utilisée pour allumer ou éteindre les lumières.
    private void SetSanctuaryLights(bool enabledState)
    {
        // Parcourt toutes les lumières assignées.
        foreach (Light sanctuaryLight in sanctuaryLights)
        {
            // Vérifie que la lumière existe.
            if (sanctuaryLight != null)
            {
                // Active ou désactive la lumière.
                sanctuaryLight.enabled = enabledState;
            }
        }
    }
}
