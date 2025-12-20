using UnityEngine;
using UnityEditor;
using TMPro;

/// <summary>
/// TextMeshPro 폰트 오류를 자동으로 수정하는 에디터 스크립트
/// Window > TextMeshPro > Fix Font References 메뉴에서 실행
/// </summary>
public class FixTextMeshProFont : EditorWindow
{
    [MenuItem("Window/TextMeshPro/Fix Font References")]
    public static void ShowWindow()
    {
        GetWindow<FixTextMeshProFont>("Fix TextMeshPro Font");
    }

    private void OnGUI()
    {
        GUILayout.Label("TextMeshPro 폰트 참조 수정", EditorStyles.boldLabel);
        GUILayout.Space(10);

        EditorGUILayout.HelpBox(
            "이 도구는 Scene과 Prefab의 모든 TextMeshPro 컴포넌트에서\n" +
            "누락된 폰트 참조를 찾아서 수정합니다.",
            MessageType.Info
        );

        GUILayout.Space(10);

        if (GUILayout.Button("Scene의 모든 TextMeshPro 수정", GUILayout.Height(30)))
        {
            FixSceneTextMeshPro();
        }

        GUILayout.Space(5);

        if (GUILayout.Button("프로젝트의 모든 Prefab 수정", GUILayout.Height(30)))
        {
            FixPrefabTextMeshPro();
        }

        GUILayout.Space(10);
        EditorGUILayout.HelpBox(
            "주의: Prefab 수정은 되돌릴 수 없습니다.\n" +
            "수정 전에 프로젝트를 백업하는 것을 권장합니다.",
            MessageType.Warning
        );
    }

    private static void FixSceneTextMeshPro()
    {
        int fixedCount = 0;
        TMP_FontAsset defaultFont = FindDefaultFont();

        if (defaultFont == null)
        {
            EditorUtility.DisplayDialog(
                "오류",
                "기본 폰트를 찾을 수 없습니다.\n" +
                "먼저 Window > TextMeshPro > Import TMP Essential Resources를 실행하세요.",
                "확인"
            );
            return;
        }

        TextMeshProUGUI[] allTexts = FindObjectsOfType<TextMeshProUGUI>(true);
        
        foreach (var text in allTexts)
        {
            if (text.font == null || text.font.name == "Missing")
            {
                text.font = defaultFont;
                EditorUtility.SetDirty(text);
                fixedCount++;
            }
        }

        EditorUtility.DisplayDialog(
            "완료",
            $"Scene에서 {fixedCount}개의 TextMeshPro 컴포넌트를 수정했습니다.",
            "확인"
        );
    }

    private static void FixPrefabTextMeshPro()
    {
        int fixedCount = 0;
        TMP_FontAsset defaultFont = FindDefaultFont();

        if (defaultFont == null)
        {
            EditorUtility.DisplayDialog(
                "오류",
                "기본 폰트를 찾을 수 없습니다.\n" +
                "먼저 Window > TextMeshPro > Import TMP Essential Resources를 실행하세요.",
                "확인"
            );
            return;
        }

        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab");
        
        foreach (string guid in prefabGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            
            if (prefab == null) continue;

            TextMeshProUGUI[] texts = prefab.GetComponentsInChildren<TextMeshProUGUI>(true);
            bool modified = false;

            foreach (var text in texts)
            {
                if (text.font == null || text.font.name == "Missing")
                {
                    text.font = defaultFont;
                    modified = true;
                    fixedCount++;
                }
            }

            if (modified)
            {
                EditorUtility.SetDirty(prefab);
                PrefabUtility.SavePrefabAsset(prefab);
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog(
            "완료",
            $"프로젝트의 {fixedCount}개의 TextMeshPro 컴포넌트를 수정했습니다.",
            "확인"
        );
    }

    private static TMP_FontAsset FindDefaultFont()
    {
        // 1. 프로젝트의 ThinDungGeunMo SDF 폰트 찾기
        TMP_FontAsset customFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
            "Assets/Fonts/ThinDungGeunMo SDF.asset"
        );

        if (customFont != null)
        {
            return customFont;
        }

        // 2. TextMeshPro 기본 폰트 찾기
        TMP_FontAsset[] allFonts = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
        
        foreach (var font in allFonts)
        {
            if (font.name.Contains("LiberationSans") || font.name.Contains("SDF"))
            {
                return font;
            }
        }

        // 3. 백업 폴더에서 찾기
        TMP_FontAsset backupFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
            "Assets/TextMesh Pro.backup/Resources/Fonts & Materials/LiberationSans SDF.asset"
        );

        return backupFont;
    }
}

