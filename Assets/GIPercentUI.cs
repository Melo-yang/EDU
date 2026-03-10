using UnityEngine;
using TMPro;

public class GIPercentUI : MonoBehaviour
{
    // 0~200，初始100，每次+-25
    private int T = 100, M = 100, L = 100, H = 100;
    private const int STEP = 25;
    private const int MIN = 0;
    private const int MAX = 200;

    // 权重
    private const float w1 = 0.2f, w2 = 0.2f, w3 = 0.4f, w4 = 0.2f;

    [Header("UI Texts (on screen)")]
    public TMP_Text tValueText;
    public TMP_Text mValueText;
    public TMP_Text lValueText;
    public TMP_Text hValueText;
    public TMP_Text giText;

    [Header("Grow Days UI")]
    public TMP_Text growDaysText;     // 在页面上显示生长天数的Text

    [Header("Grow Days Settings")]
    public float defaultDays = 100f;  // 默认生长天数
    public float minGI = 0.01f;       // 防止GI为0导致除0（可按需调大/调小）

    [Header("Day Query UI")]
    public TMP_InputField dayInputField; // 输入想查看“第几天”
    public TMP_Text stageText;           // 显示当前阶段信息（可选）

    [Header("Stage Models (1~4)")]
    public GameObject stageModel1;
    public GameObject stageModel2;
    public GameObject stageModel3;
    public GameObject stageModel4;

    private void Start()
    {
        Refresh();
        // 默认先显示第1阶段（可按需删掉）
        ShowStageModel(1);
    }

    // --- Button events (绑定到 OnClick) ---
    public void TPlus()  { T = Clamp(T + STEP); Refresh(); }
    public void TMinus() { T = Clamp(T - STEP); Refresh(); }

    public void MPlus()  { M = Clamp(M + STEP); Refresh(); }
    public void MMinus() { M = Clamp(M - STEP); Refresh(); }

    public void LPlus()  { L = Clamp(L + STEP); Refresh(); }
    public void LMinus() { L = Clamp(L - STEP); Refresh(); }

    public void HPlus()  { H = Clamp(H + STEP); Refresh(); }
    public void HMinus() { H = Clamp(H - STEP); Refresh(); }

    // 绑定到“查看阶段”按钮（或者输入框EndEdit也可以绑这个）
    public void ApplyDayInput()
    {
        if (dayInputField == null)
        {
            if (stageText) stageText.text = "未绑定 dayInputField";
            return;
        }

        string s = dayInputField.text.Trim();
        if (!int.TryParse(s, out int day))
        {
            if (stageText) stageText.text = "请输入有效天数（整数）";
            return;
        }

        SetStageByDay(day);
    }

    private int Clamp(int v) => Mathf.Clamp(v, MIN, MAX);

    private float GI()
    {
        float t = T / 100f;
        float m = M / 100f;
        float l = L / 100f;
        float h = H / 100f;
        return w1 * t + w2 * m + w3 * l + w4 * h;
    }

    private float GrowDays()
    {
        float gi = Mathf.Max(GI(), minGI);
        return defaultDays * (1f / gi);
    }

    // 根据输入的“第几天”，把总天数均分为4份，得到阶段1~4
    private void SetStageByDay(int day)
    {
        float totalDays = GrowDays();
        float quarter = totalDays / 4f;

        int stageIndex;
        if (day <= 0) stageIndex = 1;
        else if (day <= quarter) stageIndex = 1;
        else if (day <= quarter * 2f) stageIndex = 2;
        else if (day <= quarter * 3f) stageIndex = 3;
        else stageIndex = 4;

        if (stageText)
            stageText.text = $"Day {day} / Total {totalDays:0.#} -> Stage {stageIndex}";

        ShowStageModel(stageIndex);
    }

    // 显示对应阶段模型（其余隐藏）
    private void ShowStageModel(int stageIndex)
    {
        if (stageModel1) stageModel1.SetActive(stageIndex == 1);
        if (stageModel2) stageModel2.SetActive(stageIndex == 2);
        if (stageModel3) stageModel3.SetActive(stageIndex == 3);
        if (stageModel4) stageModel4.SetActive(stageIndex == 4);
    }

    private void Refresh()
    {
        if (tValueText) tValueText.text = $"{T}%";
        if (mValueText) mValueText.text = $"{M}%";
        if (lValueText) lValueText.text = $"{L}%";
        if (hValueText) hValueText.text = $"{H}%";

        float gi = GI();
        if (giText) giText.text = $"GI = {gi:0.##}";

        if (growDaysText) growDaysText.text = $"Grow Days = {GrowDays():0.#}";

        // ✅ 如果输入框里已经有数字，则在你点击 +/- 改变GI时，阶段也会跟着更新
        if (dayInputField && int.TryParse(dayInputField.text.Trim(), out int day))
        {
            SetStageByDay(day);
        }
    }
}