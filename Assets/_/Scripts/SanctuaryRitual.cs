
using UnityEngine;
using UnityEngine.Playables;

// Ce script gère le déroulement du rituel du sanctuaire.
public class SanctuaryRitual : MonoBehaviour
{
    // Affiche la catégorie Timeline dans l'Inspector.
    [Header("Timeline du rituel")]

    // Référence vers la Timeline qui anime le début du rituel.
    public PlayableDirector ritualTimeline;

    // Affiche la catégorie Timer dans l'Inspector.
    [Header("Timer final")]

    // Référence vers notre script FinalRitualTimer existant.
    public FinalRitualTimer finalTimer;

    // Affiche la catégorie Faisceaux dans l'Inspector.
    [Header("Faisceaux")]

    // Les trois faisceaux rouges, dans l'ordre des sceaux.
    public GameObject[] redBeams = new GameObject[3];

    // Les trois faisceaux verts, dans le même ordre.
    public GameObject[] greenBeams = new GameObject[3];

    // Affiche la catégorie Cachettes dans l'Inspector.
    [Header("Interactions des cachettes")]

    // Contient uniquement les zones d'interaction des cachettes.
    public GameObject[] hidingInteractions;

    // Indique si le rituel a commencé.
    private bool ritualStarted = false;

    // Indique si la phase finale est déjà lancée.
    private bool finalPhaseStarted = false;

    // Mémorise les trois sceaux détruits.
    private bool[] brokenSeals = new bool[3];

    // Compte le nombre de sceaux détruits.
    private int brokenSealCount = 0;

    // Cette fonction est appelée par le CES de la boîte à musique.
    public void StartRitual()
    {
        // Si le rituel a déjà commencé, on arrête.
        if (ritualStarted)
            return;

        // Vérifie que la Timeline existe.
        if (ritualTimeline == null)
        {
            // Affiche un avertissement si elle manque.
            Debug.LogWarning("Timeline du rituel manquante !");

            // Empêche le lancement sans Timeline.
            return;
        }

        // Indique que le rituel a commencé.
        ritualStarted = true;

        // Lance la Timeline du rituel.
        ritualTimeline.Play();

        // Affiche un message dans la Console.
        Debug.Log("RITUEL COMMENCÉ !");
    }

    // Fonction appelée par le CES du premier sceau.
    public void BreakSeal1()
    {
        // Détruit le sceau numéro 1.
        BreakSeal(0);
    }

    // Fonction appelée par le CES du deuxième sceau.
    public void BreakSeal2()
    {
        // Détruit le sceau numéro 2.
        BreakSeal(1);
    }

    // Fonction appelée par le CES du troisième sceau.
    public void BreakSeal3()
    {
        // Détruit le sceau numéro 3.
        BreakSeal(2);
    }

    // Fonction commune qui traite la destruction d'un sceau.
    private void BreakSeal(int index)
    {
        // Empêche de briser un sceau avant le rituel.
        if (!ritualStarted)
            return;

        // Empêche de recompter un sceau déjà détruit.
        if (brokenSeals[index])
            return;

        // Mémorise que ce sceau est détruit.
        brokenSeals[index] = true;

        // Augmente le nombre de sceaux détruits.
        brokenSealCount++;

        // Vérifie que le faisceau rouge existe.
        if (index < redBeams.Length && redBeams[index] != null)
        {
            // Désactive le faisceau rouge correspondant.
            redBeams[index].SetActive(false);
        }

        // Vérifie que le faisceau vert existe.
        if (index < greenBeams.Length && greenBeams[index] != null)
        {
            // Active le faisceau vert correspondant.
            greenBeams[index].SetActive(true);
        }

        // Affiche la progression dans la Console.
        Debug.Log("Sceaux détruits : " + brokenSealCount + "/3");

        // Vérifie si les trois sceaux sont détruits.
        if (brokenSealCount == 3)
        {
            // Lance automatiquement la phase finale.
            StartFinalPhase();
        }
    }

    // Lance la phase de survie de 60 secondes.
    private void StartFinalPhase()
    {
        // Empêche de lancer cette phase deux fois.
        if (finalPhaseStarted)
            return;

        // Mémorise que la phase finale a commencé.
        finalPhaseStarted = true;

        // Parcourt toutes les zones de cachette assignées.
        foreach (GameObject hidingInteraction in hidingInteractions)
        {
            // Vérifie que la zone existe.
            if (hidingInteraction != null)
            {
                // Empêche le joueur d'utiliser cette cachette.
                hidingInteraction.SetActive(false);
            }
        }

        // Vérifie que le script du timer existe.
        if (finalTimer != null)
        {
            // Lance les 60 secondes grâce à ton ancien script.
            finalTimer.StartRitual();
        }
        else
        {
            // Signale si le timer n'est pas assigné.
            Debug.LogError("FinalRitualTimer non assigné !");
        }

        // Affiche le début de la phase finale.
        Debug.Log("PHASE FINALE : SURVIVEZ 60 SECONDES !");
    }
}
