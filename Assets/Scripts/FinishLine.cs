using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;


public class FinishLine : MonoBehaviour
{
    [SerializeField] TMP_Text winnerText;
    [SerializeField] float sceneRestartDelay = 1f;
    [SerializeField] ParticleSystem winnerParticles;
    void Start()
    {
        winnerText.gameObject.SetActive(false);
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Player");
        if (collision.gameObject.layer == layerIndex) 
        { 
            winnerParticles.Play();
            winnerText.gameObject.SetActive(true);
            Invoke("LoadNextLevel", sceneRestartDelay);
        }
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(0);
    }

    void LoadNextLevel()
    {
        SceneController.sceneControllerInstance.NextLevel();
    }
}
