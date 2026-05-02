using UnityEngine;
using UnityEditor;

// CWNU Tools > Furniture Absorbable Tool
// Hierarchy에서 가구 오브젝트 선택 후 버튼 클릭 →
// ItemPickup + Collider(없으면 MeshCollider) 자동 추가 / 롤백 가능
public class FurnitureAbsorbableTool : EditorWindow
{
    private enum Tab { Convert, Rollback }
    private Tab currentTab = Tab.Convert;

    private ItemData defaultItemData;
    private bool     addCollider  = true;
    private bool     removeCollider = false;
    private int      lastCount    = 0;
    private string   lastAction   = "";

    [MenuItem("CWNU Tools/Furniture Absorbable Tool")]
    public static void OpenWindow()
    {
        GetWindow<FurnitureAbsorbableTool>("Furniture Absorbable Tool");
    }

    private void OnGUI()
    {
        currentTab = (Tab)GUILayout.Toolbar((int)currentTab, new string[] { "변환", "롤백" });
        EditorGUILayout.Space();

        if (currentTab == Tab.Convert) DrawConvertTab();
        else                           DrawRollbackTab();
    }

    // ── 변환 탭 ─────────────────────────────────────────
    private void DrawConvertTab()
    {
        GUILayout.Label("가구 → Absorbable Item 변환", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        int selected = Selection.gameObjects.Length;
        EditorGUILayout.HelpBox(
            selected > 0 ? $"선택된 오브젝트: {selected}개" : "Hierarchy에서 변환할 가구를 선택하세요.",
            selected > 0 ? MessageType.Info : MessageType.Warning);

        EditorGUILayout.Space();

        defaultItemData = (ItemData)EditorGUILayout.ObjectField(
            "기본 ItemData (공통 적용)", defaultItemData, typeof(ItemData), false);
        EditorGUILayout.HelpBox("비워두면 ItemPickup만 추가, ItemData는 나중에 직접 연결.", MessageType.None);

        EditorGUILayout.Space();
        addCollider = EditorGUILayout.Toggle("Collider 없으면 MeshCollider 추가", addCollider);
        EditorGUILayout.Space();

        GUI.enabled = selected > 0;
        if (GUILayout.Button("Absorbable 변환 실행", GUILayout.Height(35)))
        {
            if (EditorUtility.DisplayDialog("Absorbable 변환",
                $"선택된 {selected}개 오브젝트에 ItemPickup을 추가합니다.\n계속하시겠습니까?",
                "실행", "취소"))
                Convert();
        }
        GUI.enabled = true;

        if (lastAction == "convert" && lastCount > 0)
        {
            EditorGUILayout.Space();
            EditorGUILayout.HelpBox($"완료: {lastCount}개 변환됨", MessageType.Info);
        }
    }

    // ── 롤백 탭 ─────────────────────────────────────────
    private void DrawRollbackTab()
    {
        GUILayout.Label("Absorbable 롤백 — ItemPickup 제거", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        int selected = Selection.gameObjects.Length;
        EditorGUILayout.HelpBox(
            selected > 0 ? $"선택된 오브젝트: {selected}개" : "롤백할 오브젝트를 선택하세요.",
            selected > 0 ? MessageType.Info : MessageType.Warning);

        EditorGUILayout.Space();
        removeCollider = EditorGUILayout.Toggle("추가된 MeshCollider/BoxCollider도 제거", removeCollider);
        EditorGUILayout.HelpBox("원래부터 Collider가 있던 오브젝트는 영향 없음 (수동 확인 권장).", MessageType.Warning);
        EditorGUILayout.Space();

        GUI.enabled = selected > 0;
        if (GUILayout.Button("롤백 실행", GUILayout.Height(35)))
        {
            if (EditorUtility.DisplayDialog("롤백 확인",
                $"선택된 {selected}개에서 ItemPickup을 제거합니다.\n계속하시겠습니까?",
                "제거", "취소"))
                Rollback();
        }
        GUI.enabled = true;

        if (lastAction == "rollback" && lastCount > 0)
        {
            EditorGUILayout.Space();
            EditorGUILayout.HelpBox($"완료: {lastCount}개 롤백됨", MessageType.Info);
        }
    }

    // ── 변환 실행 ────────────────────────────────────────
    private void Convert()
    {
        lastCount = 0;
        Undo.SetCurrentGroupName("Furniture To Absorbable");
        int undoGroup = Undo.GetCurrentGroup();

        foreach (GameObject obj in Selection.gameObjects)
        {
            ItemPickup pickup = obj.GetComponent<ItemPickup>();
            if (pickup == null)
                pickup = Undo.AddComponent<ItemPickup>(obj);

            if (defaultItemData != null && pickup.itemData == null)
                pickup.itemData = defaultItemData;

            if (addCollider && obj.GetComponent<Collider>() == null)
            {
                MeshFilter mf = obj.GetComponentInChildren<MeshFilter>();
                if (mf != null)
                {
                    MeshCollider mc = Undo.AddComponent<MeshCollider>(obj);
                    mc.sharedMesh = mf.sharedMesh;
                }
                else
                {
                    Undo.AddComponent<BoxCollider>(obj);
                }
            }

            EditorUtility.SetDirty(obj);
            lastCount++;
        }

        Undo.CollapseUndoOperations(undoGroup);
        lastAction = "convert";
        Debug.Log($"[FurnitureAbsorbableTool] {lastCount}개 변환 완료");
        Repaint();
    }

    // ── 롤백 실행 ────────────────────────────────────────
    private void Rollback()
    {
        lastCount = 0;
        Undo.SetCurrentGroupName("Rollback Absorbable");
        int undoGroup = Undo.GetCurrentGroup();

        foreach (GameObject obj in Selection.gameObjects)
        {
            ItemPickup pickup = obj.GetComponent<ItemPickup>();
            if (pickup != null)
            {
                Undo.DestroyObjectImmediate(pickup);
                lastCount++;
            }

            if (removeCollider)
            {
                foreach (var col in obj.GetComponents<MeshCollider>())
                    Undo.DestroyObjectImmediate(col);
                foreach (var col in obj.GetComponents<BoxCollider>())
                    Undo.DestroyObjectImmediate(col);
            }

            EditorUtility.SetDirty(obj);
        }

        Undo.CollapseUndoOperations(undoGroup);
        lastAction = "rollback";
        Debug.Log($"[FurnitureAbsorbableTool] {lastCount}개 롤백 완료");
        Repaint();
    }

    private void OnSelectionChange() => Repaint();
}
