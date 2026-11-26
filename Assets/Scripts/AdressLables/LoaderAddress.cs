using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class LoaderAddress : MonoBehaviour
{
    [SerializeField] AssetReference assetScene;



    public void LoadScene()
    {
        var handle = assetScene.LoadSceneAsync();
        handle.Completed += OnSceneLoaded;
    }

    private void OnSceneLoaded(AsyncOperationHandle<UnityEngine.ResourceManagement.ResourceProviders.SceneInstance> handle)
    {
        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            Debug.Log("—цена успешно загружена с сервера.");
        }
        else
        {
            Debug.LogError($"ќшибка загрузки сцены: {handle.OperationException}");
        }
    }
}
