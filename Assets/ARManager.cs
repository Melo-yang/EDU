using UnityEngine;
using UnityEngine.SceneManagement;

public class ARManager : MonoBehaviour
{
    // 各植物对应的场景名（可在 Inspector 中修改，需与 Build Settings 中的场景名一致）
    [Header("Scene Names")]
    [SerializeField] string palmSceneName = "PalmGrowthScene";      // 棕榈
    [SerializeField] string pineSceneName = "PineGrowthScene";      // 松树
    [SerializeField] string yeziSceneName = "YeziGrowthScene";      // 椰子
    [SerializeField] string sunflowerSceneName = "SunflowerGrowthScene"; // 【新增】向日葵

    // --- 识别事件 (绑定到 ImageTarget 的 OnTargetFound) ---

    // 绑定到 PalmImageTarget
    public void OnPalmFound()
    {
        Debug.Log("SCAN SUCCESS: PalmTree Found!");
        PlayerPrefs.SetString("SelectedPlant", "PalmTree");
        PlayerPrefs.Save();
    }

    // 绑定到 PineImageTarget
    public void OnPineFound()
    {
        Debug.Log("SCAN SUCCESS: PineTree Found!");
        PlayerPrefs.SetString("SelectedPlant", "PineTree");
        PlayerPrefs.Save();
    }

    // 绑定到 YeziImageTarget
    public void OnYeziFound()
    {
        Debug.Log("SCAN SUCCESS: YeziTree Found!");
        PlayerPrefs.SetString("SelectedPlant", "YeziTree");
        PlayerPrefs.Save();
    }

    // 【新增】绑定到 SunflowerImageTarget
    public void OnSunflowerFound()
    {
        Debug.Log("SCAN SUCCESS: Sunflower Found!");
        PlayerPrefs.SetString("SelectedPlant", "Sunflower");
        PlayerPrefs.Save();
    }

    // --- 跳转按钮逻辑 (绑定到 Start Button) ---

    public void GoToGrowth()
    {
        PlayerPrefs.Save();
        string plantName = PlayerPrefs.GetString("SelectedPlant", "");

        // 根据记录的名字，决定去哪个场景
        string sceneToLoad = plantName switch
        {
            "PalmTree" => palmSceneName,
            "PineTree" => pineSceneName,
            "YeziTree" => yeziSceneName,

            // 【新增】跳转分支
            "Sunflower" => sunflowerSceneName,

            _ => palmSceneName // 默认 (没扫到或者记录为空时去棕榈)
        };

        Debug.Log("跳转到生长场景: " + sceneToLoad);

        // 执行跳转
        if (Application.CanStreamedLevelBeLoaded(sceneToLoad))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
        else
        {
            Debug.LogError($"场景 '{sceneToLoad}' 无法加载！请检查 Build Settings 是否添加了该场景。");
        }
    }
}