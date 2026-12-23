using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    [SerializeField] private int _sceneIndexToLoad = 0;

    public void ChangeScene()
    {
        SceneManager.LoadScene(_sceneIndexToLoad);
    }
}