using UnityEngine;

public class CharacterSelectManager : MonoBehaviour
{
    [SerializeField] GameObject scoreCanvas;
    [SerializeField] GameObject chickySprite;
    [SerializeField] GameObject froggySprite;
    [SerializeField] GameObject foxySprite;
    
    void Start()
    {
        //Pausing the game
        Time.timeScale = 0;
    }

    void BeginGame()
    {
        Time.timeScale = 1;
        scoreCanvas.SetActive(true);
        gameObject.SetActive(false);
    }

    public void ChooseChick()
    {
        chickySprite.SetActive(true);
        BeginGame();
    }

    public void ChooseFroggy()
    {
        froggySprite.SetActive(true);
        BeginGame();
    }

    public void ChooseFoxy()
    {
        foxySprite.SetActive(true);
        BeginGame();
    }
}
