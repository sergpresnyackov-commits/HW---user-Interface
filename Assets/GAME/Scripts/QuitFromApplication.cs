using UnityEngine;

public class QuitFromApplication : MonoBehaviour
{
    public void Quit()
    {

#if UNITY_EDITOR
        Debug.Log("Application quit");
#else
        Application.Quit();
#endif

    }
}
