
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using System.Collections;

// Ce script gère la transition vers les 60 secondes finales.
public class FinalPhaseTransition : MonoBehaviour
{
    // =========================
    // CRI DE L'ENTITÉ
    // =========================

    // Crée une catégorie dans l'Inspector.
    [Header("Cri de l'entité")]

    // AudioSource contenant le cri du monstre.
    public AudioSource entityScream;


    // =========================
    // CAMERA SHAKE
    // =========================

    // Crée une catégorie dans l'Inspector.
    [Header("Camera Shake")]

    // Événement qui déclenche le tremblement de caméra.
    public UnityEvent onCameraShake;


    // =========================
    // LUMIÈRES DU SANCTUAIRE
    // =========================

    // Crée une catégorie dans l'Inspector.
    [Header("Lumières à éteindre")]

    // Lumières du sanctuaire qui doivent s'éteindre.
    // Ne pas ajouter la flashlight dans ce tableau.
    public Light[] sanctuaryLights;


    // =========================
    // FLASHLIGHT FINALE
    // =========================

    // Crée une catégorie dans l'Inspector.
    [Header("Flashlight finale")]

    // Lumière de la lampe de poche du joueur.
    public Light playerFlashlight;

    // Nouvelle intensité pendant la phase finale.
    public float finalFlashlightIntensity = 80f;

    // Nouvelle portée pendant la phase finale.
    public float finalFlashlightRange = 40f;


    // =========================
    // ENTITÉ
    // =========================

    // Crée une catégorie dans l'Inspector.
    [Header("Entité")]

    // Script qui contrôle les déplacements du monstre.
    public NPCFollower monsterFollower;


    // =========================
    // CACHETTES
    // =========================

    // Crée une catégorie dans l'Inspector.
    [Header("Cachettes")]

    // Interactions CES des cachettes à désactiver.
    public GameObject[] hidingInteractions;


    // =========================
    // TIMER FINAL
    // =========================

    // Crée une catégorie dans l'Inspector.
    [Header("Timer final")]

    // Référence vers le script des 60 secondes.
    public FinalRitualTimer finalTimer;


    // =========================
    // RÉGLAGES DU VACILLEMENT
    // =========================

    // Crée une catégorie dans l'Inspector.
    [Header("Réglages du vacillement")]

    // Nombre de clignotements avant le blackout.
    public int flickerCount = 6;

    // Temps pendant lequel les lumières restent éteintes.
    public float lightsOffDuration = 0.12f;

    // Temps pendant lequel les lumières restent allumées.
    public float lightsOnDuration = 0.12f;

    // Délai supplémentaire avant le blackout définitif.
    public float blackoutDelay = 0f;


    // =========================
    // VARIABLE INTERNE
    // =========================

    // Empêche de déclencher plusieurs fois la transition.
    private bool transitionStarted = false;


    // =========================
    // COMMENCER LA TRANSITION
    // =========================

    // Fonction appelée par le CES après les trois sceaux.
    public void StartFinalSequence()
    {
        // Vérifie si la transition a déjà commencé.
        if (transitionStarted)
            return;

        // Indique que la transition a commencé.
        transitionStarted = true;

        // Lance les événements dans le bon ordre.
        StartCoroutine(FinalSequence());
    }


    // =========================
    // SÉQUENCE FINALE
    // =========================

    // Cette fonction déroule les effets dans le bon ordre.
    private IEnumerator FinalSequence()
    {
        // Vérifie que le son du cri existe.
        if (entityScream != null)
        {
            // Joue le cri du monstre.
            entityScream.Play();
        }

        // Déclenche le Camera Shake configuré dans Unity.
        onCameraShake.Invoke();


        // =========================
        // VACILLEMENT DES LUMIÈRES
        // =========================

        // Répète les clignotements selon la valeur choisie.
        for (int i = 0; i < flickerCount; i++)
        {
            // Éteint temporairement les lumières.
            SetSanctuaryLights(false);

            // Attend pendant la durée choisie.
            yield return new WaitForSeconds(lightsOffDuration);

            // Rallume temporairement les lumières.
            SetSanctuaryLights(true);

            // Attend pendant la durée choisie.
            yield return new WaitForSeconds(lightsOnDuration);
        }

        // Attend un dernier délai avant le blackout.
        yield return new WaitForSeconds(blackoutDelay);


        // =========================
        // BLACKOUT FINAL
        // =========================

        // Éteint définitivement les lumières du sanctuaire.
        SetSanctuaryLights(false);

        // Passe l'éclairage ambiant en mode couleur unique.
        RenderSettings.ambientMode = AmbientMode.Flat;

        // Rend la lumière ambiante complètement noire.
        RenderSettings.ambientLight = Color.black;

        // Supprime l'intensité des réflexions de l'environnement.
        RenderSettings.reflectionIntensity = 0f;


        // =========================
        // AUGMENTATION DE LA FLASHLIGHT
        // =========================

        // Vérifie que la flashlight existe.
        if (playerFlashlight != null)
        {
            // Augmente son intensité pendant la phase finale.
            playerFlashlight.intensity = finalFlashlightIntensity;

            // Augmente sa portée pendant la phase finale.
            playerFlashlight.range = finalFlashlightRange;
        }


        // =========================
        // DÉSACTIVATION DES CACHETTES
        // =========================

        // Parcourt les interactions des cachettes.
        foreach (GameObject hidingInteraction in hidingInteractions)
        {
            // Vérifie que l'interaction existe.
            if (hidingInteraction != null)
            {
                // Empêche le joueur d'utiliser cette cachette.
                hidingInteraction.SetActive(false);
            }
        }


        // =========================
        // MONSTRE PLUS DANGEREUX
        // =========================

        // Vérifie que le NPCFollower existe.
        if (monsterFollower != null)
        {
            // Augmente sa vitesse et sa distance de détection.
            monsterFollower.ActivateFinalChase();
        }


        // =========================
        // DÉCLENCHEMENT DU TIMER
        // =========================

        // Vérifie que le script du timer existe.
        if (finalTimer != null)
        {
            // Lance la séquence du timer.
            // Si tu as ajouté le dialogue de la petite fille,
            // son délai sera géré par FinalRitualTimer.
            finalTimer.StartRitual();
        }
        else
        {
            // Affiche une erreur si le timer est absent.
            Debug.LogError("FinalRitualTimer non assigné !");
        }

        // Confirme que la phase finale est activée.
        Debug.Log("BLACKOUT ! PHASE FINALE ACTIVÉE !");
    }


    // =========================
    // ALLUMER / ÉTEINDRE LES LUMIÈRES
    // =========================

    // Cette fonction contrôle toutes les lumières du sanctuaire.
    private void SetSanctuaryLights(bool enabledState)
    {
        // Parcourt chaque lumière du tableau.
        foreach (Light sanctuaryLight in sanctuaryLights)
        {
            // Vérifie que la lumière existe.
            if (sanctuaryLight != null)
            {
                // Allume ou éteint la lumière.
                sanctuaryLight.enabled = enabledState;
            }
        }
    }
}
