using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; 
using TMPro; 
using UnityEngine.SceneManagement; // 【关键】引入场景管理，才能跳转

[System.Serializable]
public class GrowthStage
{
    public string stageName;       
    public float minGrowthDays;    
    public GameObject modelPrefab; 
    [TextArea] public string description;     
    public string heightInfo;      
    public string leafInfo;        
}

public class PalmGrowthController : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text stageNameText;
    public TMP_Text growDaysText;
    public TMP_Text heightText;
    public TMP_Text leafText;
    public TMP_Text descriptionText;
    public TMP_InputField daysInputField; 

    [Header("New UI Features")]
    public TMP_Text healthStatusText; // 右侧状态栏
    public TMP_Text waterPercentText; // 显示水分百分比 (50%)
    
    // 水分输入框 (Water Input)
    public TMP_InputField waterInputField;

    [Header("Environment Settings")]
    public bool isLight = true;    
    [Range(0, 100)] public float waterLevel = 50f; 

    [Header("Growth Logic")]
    public float currentGrowthDays = 0f; // 实际生效的天数
    public float targetGrowthDays = 0f;  // 用户输入的目标天数
    public float maxLifeSpan = 25000f; 
    public bool isDead = false;
    
    // 连续恶劣环境计数器
    private int badConditionDays = 0;
    private const int DEATH_THRESHOLD = 30; 

    [Header("Stages Data")]
    public List<GrowthStage> stages; 
    [Header("Model Container")]
    public Transform modelSpawnPoint; 

    private int currentStageIndex = -1;
    private GameObject currentModelInstance;

    void Start()
    {
        UpdateStage(0); 
        UpdateUI(); 
        CheckHealthStatus(); 
        
        // 初始化水分输入框
        if (waterInputField != null)
            waterInputField.text = waterLevel.ToString();
    }

    // --- 核心功能：点击"Grow"按钮 ---
    public void SimulateOneDay()
    {
        if (isDead) 
        {
            healthStatusText.text = "Plant is DEAD.\nCannot grow anymore.";
            return; 
        }

        // 1. 检查环境
        bool lightOK = isLight;
        bool waterOK = waterLevel >= 20f && waterLevel <= 80f;

        // 2. 只有环境适宜，才允许“生长”到目标天数
        if (lightOK && waterOK)
        {
            if (targetGrowthDays > currentGrowthDays)
            {
                // 成功生长！更新实际天数
                currentGrowthDays = targetGrowthDays;
                
                // 检查是否老死
                if (currentGrowthDays >= maxLifeSpan)
                {
                    Die("Died of old age.");
                }
                else
                {
                    // 正常更新模型和状态
                    CheckGrowthStage();
                    healthStatusText.text = "Growth Successful!";
                    healthStatusText.color = Color.green;
                    
                    // 重置恶劣计数
                    badConditionDays = 0;
                }
            }
            else
            {
                healthStatusText.text = "Target days must be\ngreater than current!";
                healthStatusText.color = Color.yellow;
            }
        }
        else
        {
            // 环境恶劣，拒绝生长
            string reason = "";
            if (!lightOK) reason += "Need Light! ";
            if (!waterOK) reason += "Check Water! ";
            
            healthStatusText.text = $"Growth Failed!\n{reason}";
            healthStatusText.color = Color.red;
            
            // 每次尝试生长失败，积累一次恶劣记录
            badConditionDays++;
            
            if (badConditionDays >= DEATH_THRESHOLD)
            {
                Die("Died from poor care.");
            }
        }

        UpdateUI();
    }

    // --- 辅助函数 ---

    void CheckHealthStatus()
    {
        if (isDead) return;

        string status = "Status: Healthy";
        Color color = Color.green;

        if (!isLight)
        {
            status = "Warning: Lack of Light!";
            color = Color.yellow;
        }
        else if (waterLevel < 20f)
        {
            status = "Warning: Water too Low!";
            color = Color.red;
        }
        else if (waterLevel > 80f)
        {
            status = "Warning: Water too High!";
            color = Color.red;
        }

        if (healthStatusText != null)
        {
            healthStatusText.text = status;
            healthStatusText.color = color;
        }
    }

    void Die(string reason)
    {
        isDead = true;
        if (healthStatusText != null)
        {
            healthStatusText.text = $"PLANT DEAD\n({reason})";
            healthStatusText.color = Color.black; 
        }
        if (currentModelInstance != null)
        {
            var renderer = currentModelInstance.GetComponentInChildren<Renderer>();
            if (renderer) renderer.material.color = Color.gray; 
        }
    }

    void UpdateUI()
    {
        // UI上显示的是实际生效的天数
        if (growDaysText != null) 
            growDaysText.text = "Grow Days: " + Mathf.FloorToInt(currentGrowthDays).ToString();
            
        // 显示水分百分比
        if (waterPercentText != null)
            waterPercentText.text = $"Water: {waterLevel:F0}%";
    }

    void CheckGrowthStage()
    {
        for (int i = stages.Count - 1; i >= 0; i--)
        {
            if (currentGrowthDays >= stages[i].minGrowthDays)
            {
                if (currentStageIndex != i)
                {
                    UpdateStage(i);
                }
                break;
            }
        }
    }

    void UpdateStage(int index)
    {
        if (index < 0 || index >= stages.Count) return;
        currentStageIndex = index;
        GrowthStage stage = stages[index];

        if (currentModelInstance != null) Destroy(currentModelInstance);
        if (stage.modelPrefab != null)
        {
            currentModelInstance = Instantiate(stage.modelPrefab, modelSpawnPoint);
            currentModelInstance.transform.localPosition = Vector3.zero;
            currentModelInstance.transform.localRotation = Quaternion.identity;
            
            if (isDead) 
            {
                var renderer = currentModelInstance.GetComponentInChildren<Renderer>();
                if (renderer) renderer.material.color = Color.gray;
            }
        }

        if (stageNameText) stageNameText.text = stage.stageName;
        if (heightText) heightText.text = "Height: " + stage.heightInfo;
        if (leafText) leafText.text = "Leaf: " + stage.leafInfo;
        if (descriptionText) descriptionText.text = stage.description;
    }

    // --- UI 绑定事件 ---

    public void SetLightMode(bool lightOn)
    {
        isLight = lightOn;
        CheckHealthStatus(); 
    }

    // 绑定到 Water InputField 的 OnEndEdit 事件
    public void SetWaterFromInput(string text)
    {
        if (float.TryParse(text, out float value))
        {
            // 限制范围 0-100
            value = Mathf.Clamp(value, 0f, 100f);
            
            waterLevel = value;
            
            // 同步输入框文字
            if (waterInputField != null)
                waterInputField.text = waterLevel.ToString();
            
            UpdateUI();
            CheckHealthStatus();
            
            Debug.Log($"水分已设置为: {waterLevel}%");
        }
    }
    
    // 绑定到 InputField 的 OnEndEdit
    public void SetDaysManually(string daysStr)
    {
        if (float.TryParse(daysStr, out float days))
        {
            targetGrowthDays = days; 
            Debug.Log($"目标天数已设定为: {targetGrowthDays}，请点击 Grow 确认生长");
            
            if (healthStatusText && !isDead)
            {
                healthStatusText.text = "Target set.\nCheck conditions & Click Grow!";
                healthStatusText.color = Color.cyan;
            }
        }
    }

    // 【新增】返回 HomeScene 场景
    public void ReturnToHome()
    {
        // 加载名为 "HomeScene" 的场景
        // 注意：必须在 Build Settings 里添加这个场景，且名字必须完全一致
        SceneManager.LoadScene("HomeScene");
        Debug.Log("正在返回 HomeScene...");
    }
}