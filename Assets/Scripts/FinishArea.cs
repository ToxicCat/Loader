using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishArea : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Cargo") || (other.transform.parent != null && other.transform.parent.CompareTag("Cargo")))
        {
            Debug.Log("Груз доставлен! Перезапуск...");
            RestartScene();
        }
    }

    void RestartScene()
    {

       // int currentIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(0);
    }
}