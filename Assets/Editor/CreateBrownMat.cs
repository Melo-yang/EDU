using UnityEditor;
using UnityEngine;

public class CreateBrownMat
{
    [MenuItem("Tools/Create/Brown Material")]
    public static void Create()
    {
        // 你的颜色（从图中取样）
        Color col = new Color(1.0f, 0.9608f, 0.6392f, 1f);

        // 优先尝试 URP Lit（如果你的项目是URP）
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");

        // 否则退回内置 Standard（默认渲染管线）
        if (shader == null)
            shader = Shader.Find("Standard");

        if (shader == null)
        {
            Debug.LogError("找不到可用的 Shader：URP Lit 或 Standard。请确认你的渲染管线。");
            return;
        }

        Material mat = new Material(shader);

        // URP Lit 用 _BaseColor；Standard 用 _Color
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", col);
        if (mat.HasProperty("_Color"))     mat.SetColor("_Color", col);

        const string path = "Assets/BrownFromPicker.mat";
        AssetDatabase.CreateAsset(mat, path);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("已生成材质: " + path);
        Selection.activeObject = mat;
    }
}