using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class CrashDetector : MonoBehaviour
{
    [SerializeField] TMP_Text looserText;
    [SerializeField] Button tryAgain_btn;
    [SerializeField] ParticleSystem looserParticles;

    PlayerController playerController;
    void Start()
    {
        looserText.gameObject.SetActive(false);
        tryAgain_btn.gameObject.SetActive(false);
        tryAgain_btn.onClick.AddListener(OnBtnClick);
        playerController = FindFirstObjectByType<PlayerController>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");
        if (collision.gameObject.layer == layerIndex) 
        {
            looserParticles.Play();
            playerController.bControlPlayer = false;
            looserText.gameObject.SetActive(true);
            tryAgain_btn.gameObject.SetActive(true);
        }
    }

    void OnBtnClick()
    {
        SceneManager.LoadScene(0);
    }
}
