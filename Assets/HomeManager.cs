using UnityEngine;
using UnityEngine.SceneManagement; 

public class HomeManager : MonoBehaviour
{
    public void GoToScanPage()
    {
        SceneManager.LoadScene("ARScanScene");
    }
}