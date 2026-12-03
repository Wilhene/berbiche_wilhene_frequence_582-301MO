// Permet d'utiliser les fonctions principales de Unity
// comme GameObject, MonoBehaviour, Time, Debug, etc.
using UnityEngine;

// Permet d'utiliser TextMeshPro pour afficher notre timer à l'écran.
using TMPro;

// Permet d'utiliser les Coroutines pour attendre quelques secondes.
using System.Collections;


// Création de notre script FinalRitualTimer.
// MonoBehaviour permet à ce script d'être placé sur un GameObject dans Unity.
public class FinalRitualTimer : MonoBehaviour
{

    // =========================
    // TIMER
    // =========================

    // Crée une catégorie "Timer" dans l'Inspector.
    [Header("Timer")]

    // Durée de la phase de survie.
    // "public" permet de modifier cette valeur dans l'Inspector.
    public float survivalTime = 60f;


    // =========================
    // INTERFACE
    // =========================

    // Crée une catégorie "UI" dans l'Inspector.
    [Header("UI")]

    // Référence vers le texte TextMeshPro qui affichera le temps.
    public TMP_Text timerText;

    // =========================
// DIALOGUE AVANT LE TIMER
// =========================

// Crée une catégorie dans l'Inspector.
[Header("Dialogue avant la survie")]


// AudioSource contenant la voix de la petite fille.
public AudioSource girlVoice;


// Délai avant que le timer apparaisse.
// Exemple : 4 secondes pour laisser parler la petite fille.
public float dialogueDelay = 4f;


    // =========================
    // ENTITÉ
    // =========================

    // Crée une catégorie "Entité" dans l'Inspector.
    [Header("Entité")]

    // Référence vers l'Entité présente dans le sanctuaire.
    // On va utiliser cette référence pour la faire disparaître
    // lorsque le joueur survit aux 60 secondes.
    public GameObject entity;


    // =========================
    // FIN DU RITUEL
    // =========================

    // Crée une catégorie "Fin du rituel" dans l'Inspector.
    [Header("Fin du rituel")]

    // Référence vers la porte qui bloque la sortie finale.
    public GameObject finalDoor;

    // =========================
// MUSIQUE DE LA BOÎTE
// =========================

// Crée une catégorie dans l'Inspector.
[Header("Musique de la boîte à musique")]

// Référence vers l'AudioSource de la boîte à musique.
public AudioSource musicBoxAudio;


    // =========================
    // VARIABLES INTERNES
    // =========================

    // Contient le temps restant actuellement.
    // "private" = seulement ce script peut utiliser cette variable.
    private float timer;

    // Indique si la phase finale de 60 secondes a commencé.
    //
    // false = pas commencée
    // true = commencée
    private bool ritualStarted = false;

    // Indique si le joueur a terminé les 60 secondes.
    //
    // false = pas terminé
    // true = terminé
    private bool ritualFinished = false;

    // Indique si le compte à rebours descend réellement.
private bool timerRunning = false;


    // =========================
    // START
    // =========================

    // Start() est exécuté UNE FOIS lorsque ce GameObject apparaît.
    private void Start()
    {
        // On donne au timer sa valeur de départ.
        // Exemple : si survivalTime = 60,
        // alors timer devient également 60.
        timer = survivalTime;


        // Vérifie qu'un Timer Text a bien été assigné.
        // != null veut dire "il existe".
        if (timerText != null)
        {
            // Cache le texte du timer au début du niveau.
            //
            // Le joueur est encore dans la partie où
            // il doit trouver et détruire les sceaux,
            // donc on ne veut pas encore afficher le countdown.
            timerText.gameObject.SetActive(false);
        }
    }


    // =========================
    // UPDATE
    // =========================

    // Update() est exécuté à CHAQUE FRAME du jeu.
    private void Update()
    {
        // Si la phase finale n'a PAS commencé
        // OU si elle est déjà terminée...
        // Le timer descend seulement après le dialogue.
// Il s'arrête également une fois le rituel terminé.
if (!timerRunning || ritualFinished)
    return;


        // Retire du temps au timer.
        //
        // Time.deltaTime représente le temps écoulé
        // depuis la dernière frame.
        //
        // Ça permet au timer de descendre en vraies secondes.
        timer -= Time.deltaTime;


        // Empêche le timer de descendre sous zéro.
        if (timer < 0f)

            // Si timer devient négatif,
            // on le remet simplement à 0.
            timer = 0f;


        // Appelle notre fonction qui actualise
        // le texte du timer à l'écran.
        UpdateTimerUI();


        // Vérifie si le timer est arrivé à zéro.
        if (timer <= 0f)
        {
            // Si oui, le joueur a survécu
            // et on termine le rituel.
            FinishRitual();
        }
    }


    // =========================
    // COMMENCER LES 60 SECONDES
    // =========================

    // Fonction publique qui commence la phase finale.
    //
    // Comme elle est "public",
    // notre CES peut appeler cette fonction.
    //
    // IMPORTANT :
    // Dans notre jeu, cette fonction est appelée
    // APRÈS que les 3 sceaux ont été détruits.
    
    // Cette fonction est appelée par FinalPhaseTransition
    // après le blackout.
    public void StartRitual()
    {
        // Empêche de lancer le timer plusieurs fois.
        if (ritualStarted || ritualFinished)
            return;

        // Mémorise que la séquence a commencé.
        ritualStarted = true;

        // Lance le dialogue avant le compte à rebours.
        StartCoroutine(StartSurvivalAfterDialogue());
    }

    // Attend la fin du dialogue avant de lancer les 60 secondes.
    private IEnumerator StartSurvivalAfterDialogue()
    {
        // Cache le timer pendant que la petite fille parle.
        if (timerText != null)
        {
            // Désactive le texte du chronomètre.
            timerText.gameObject.SetActive(false);
        }

        // Joue la voix de la petite fille si elle existe.
        if (girlVoice != null)
        {
            // Déclenche le fichier audio.
            girlVoice.Play();
        }

        // Attend le délai configuré dans l'Inspector.
        yield return new WaitForSeconds(dialogueDelay);

        // Remet le compte à rebours à sa durée complète.
        timer = survivalTime;

        // Affiche le timer après le dialogue.
        if (timerText != null)
        {
            // Active le texte du chronomètre.
            timerText.gameObject.SetActive(true);
        }

        // Affiche immédiatement SURVIVE et 60.
        UpdateTimerUI();

        // Autorise Update() à commencer le décompte.
        timerRunning = true;

        // Affiche une confirmation dans la Console.
        Debug.Log("PHASE FINALE : SURVIVEZ 60 SECONDES !");
    }



    // =========================
    // AFFICHAGE DU TIMER
    // =========================

    // Cette fonction s'occupe uniquement
    // de modifier le texte affiché à l'écran.
    private void UpdateTimerUI()
    {
        // Vérifie que le TextMeshPro existe.
        if (timerText != null)
        {
            // Change ce qui est écrit dans le TextMeshPro.
            //
            // "\n" veut dire :
            // aller à la ligne.
            //
            // Donc :
            //
            // SURVIVE
            // 60
            //
            //
            // Mathf.CeilToInt arrondit vers le haut.
            //
            // Par exemple :
            //
            // 59.8 → 60
            // 42.3 → 43
            // 10.1 → 11
            //
            // Ça évite d'afficher quelque chose comme :
            // 59.827364 secondes.
            timerText.text = "SURVIVEZ\n" + Mathf.CeilToInt(timer);
        }
    }


    // =========================
    // FIN DU RITUEL
    // =========================

    // Cette fonction est appelée automatiquement
    // lorsque le timer atteint zéro.
    private void FinishRitual()
    {
        // Indique que le rituel est maintenant terminé.
        //
        // Grâce à ça, Update() arrêtera
        // de faire descendre le timer.
        ritualFinished = true;

        // Vérifie que l'AudioSource de la boîte à musique existe.
if (musicBoxAudio != null)
{
    // Arrête immédiatement la musique.
    musicBoxAudio.Stop();
}


        // Vérifie que notre texte existe.
        if (timerText != null)
        {
            // Remplace le countdown par un message final.
            timerText.text = "RITUEL ACCOMPLI";
        }


        // =========================
        // DÉSACTIVATION DE L'ENTITÉ
        // =========================

        // Vérifie qu'une Entité a bien été assignée
        // dans l'Inspector.
        if (entity != null)
        {
            // Désactive complètement le GameObject de l'Entité.
            //
            // Son modèle, son animation, son CES de mort,
            // etc. sont donc désactivés avec elle.
            //
            // Le joueur ne peut donc plus mourir
            // en touchant l'Entité après la fin du rituel.
            entity.SetActive(false);
        }


        // =========================
        // OUVERTURE DE LA SORTIE
        // =========================

        // Vérifie qu'une porte a été assignée
        // dans l'Inspector.
        if (finalDoor != null)
        {
            // Désactive complètement la porte.
            //
            // Elle disparaît donc
            // et le joueur peut passer.
            finalDoor.SetActive(false);
        }


        // Message de vérification dans la Console Unity.
        //
        // Si tu vois ce message,
        // ça veut dire que les 60 secondes
        // ont bien été terminées.
        Debug.Log("RITUEL TERMINÉ !");
    }
}