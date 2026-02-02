using UnityEngine;
using UnityEngine.Playables;

public class EnemyInput : MonoBehaviour
{
    public State beatState;
    [SerializeField]
    private MusicManager musicManager;

    [SerializeField]
    private Sprite highParry, medParry, lowParry, idle;

    private SpriteRenderer enemySprite;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemySprite = GetComponent<SpriteRenderer>();

    }

    void Update()
    {
        beatState = musicManager.BeatMap();
        switch (beatState)
        {
            case State.ParryHigh:
                enemySprite.sprite = highParry;
                break;
            case State.ParryMedium:
                enemySprite.sprite = medParry;
                break;
            case State.ParryLow:
                enemySprite.sprite = lowParry;
                break;
            default:
                enemySprite.sprite = idle;
                break;
        }
    }
}
