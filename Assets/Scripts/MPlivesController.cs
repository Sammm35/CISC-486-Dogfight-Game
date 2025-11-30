using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.Netcode;

public class MPlivesController : NetworkBehaviour
{
    [SerializeField] private Text pLives;
    [SerializeField] private Text eLives;
    [SerializeField] private AudioClip hit1;
    [SerializeField] private AudioClip hit2;
    [SerializeField] private AudioClip hit3;
    [SerializeField] private AudioClip hitMarker;
    [SerializeField] private AudioClip pop;
    private AudioClip[] audioClips;
    private AudioSource audioSource;
    public int startingLives;
    public NetworkVariable<int> playerLives = new NetworkVariable<int>();
    public NetworkVariable<int> enemyLives = new NetworkVariable<int>();
    int itemLives = 10;
    public static int winner = 0;

    private void Awake()
    {   // needed for the PlaySoundClientRpc function
        // hits 0-2, hitmarker = 3, pop = 4
        audioClips = new AudioClip[] { hit1, hit2, hit3, hitMarker, pop };
    }

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        playerLives.Value = startingLives;
        enemyLives.Value = startingLives;
        updateText();
    }

    private void Update()
    {
        updateText();   // updates text in a place where the client can access
    }

    public void hit(int plane, Vector3 pos)
    // planes lose 1 life for getting hit
    // plane 0 is player
    // plane 1 is enemy
    {
        if (!IsServer) return;
        int rand = Random.Range(0, 3);
        int clip = 0;
        if (rand == 0 ) { clip = 0; }
        else if (rand == 1) { clip = 1; }
        else { clip = 2; }
        if (plane == 0 && playerLives.Value > 0)
        {
            playerLives.Value--;
            PlaySoundClientRpc(clip, pos, 1);
            //PlaySoundClientRpc(3, pos, 0.45f);
        }
        else if (plane == 1 && enemyLives.Value > 0)
        {
            enemyLives.Value--;
            PlaySoundClientRpc(clip, pos, 1);
            //PlaySoundClientRpc(3, pos, 0.45f);
        }
        updateText();
        EndGameCheck();
    }

    public void crash(int plane)
    // planes lose half lives for crashing with a minumum of 3 lives lost
    // plane 0 is player
    // plane 1 is enemy
    {
        if (plane == 0)
        {
            if (playerLives.Value <= 6)
            {
                playerLives.Value -= 3;
                if (playerLives.Value <= 0) { playerLives.Value = 0; }
            }
            else { playerLives.Value = playerLives.Value / 2; }
        }
        else if (plane == 1)
        {
            if (enemyLives.Value <= 6)
            {
                enemyLives.Value -= 3;
                if (enemyLives.Value <= 0) { enemyLives.Value = 0; }
            }
            else { enemyLives.Value = enemyLives.Value / 2; }
        }
        updateText();
        EndGameCheck();
    }

    public void itemCollected(int plane, Vector3 pos)
    // planes gains health when picking up an item
    // plane 0 is player
    // plane 1 is enemy
    {
        if (plane == 0)
        {
            playerLives.Value += itemLives;
            PlaySoundClientRpc(4, pos, 1);
            audioSource.Play();

        }
        else if (plane == 1)
        {
            enemyLives.Value += itemLives;
            PlaySoundClientRpc(4, pos, 1);
        }
        updateText();
    }

    void updateText()
    {
        pLives.text = "" + playerLives.Value.ToString();
        eLives.text = "" + enemyLives.Value.ToString();

    }

    void EndGameCheck()
    {
        // winner 0 is a draw, winner 1 is player wins, winner 2 is NPC wins
        if (!IsServer) return;
        if (playerLives.Value == 0)
        {
            winner = 2;
            SceneManager.LoadScene(2);
        }
        else if (enemyLives.Value == 0)
        {
            winner = 1;
            SceneManager.LoadScene(2);
        }
    }

    [ClientRpc]
    void PlaySoundClientRpc(int clipNum, Vector3 pos, float volume)
    {
        if (clipNum < 0 || clipNum >= audioClips.Length) return;
        AudioSource.PlayClipAtPoint(audioClips[clipNum], pos, volume);
    }
}
