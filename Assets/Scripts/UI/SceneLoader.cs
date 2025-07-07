using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
	public CanvasGroup canvas;

	private const string LOADING_SCENE = "LoadingScene";
	private const string GAMEPLAY_SCENE = "Gameplay";

    private void Awake()
    {
        LoadGameplayScene();
    }

    private void LoadGameplayScene()
	{
		SceneManager.LoadSceneAsync(GAMEPLAY_SCENE, LoadSceneMode.Additive);
	}

    private void OnEnable()
    {
        SceneManager.sceneLoaded += SceneFinishedLoading;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= SceneFinishedLoading;
    }

    private void SceneFinishedLoading(Scene scene, LoadSceneMode mode)
    {
        if(scene.name == GAMEPLAY_SCENE)
        {
            canvas.alpha = 0;
        }
    }
}