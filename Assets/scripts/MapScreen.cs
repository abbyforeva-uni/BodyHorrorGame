using UnityEngine;
using UnityEngine.UI;

public enum MapNodeType { Combat, Repose }

public class MapScreen : MonoBehaviour
{
    [Header("Nodes in order")]
    public Button[] nodeButtons;

    [Header("What is on this node?")]
    public MapNodeType[] nodeTypes;

    void Awake()
    {
        if (nodeButtons == null || nodeButtons.Length == 0)
        {
            Debug.LogError("MapScreen: The Node Buttons array is empty! Drag your buttons into the Inspector.");
            return;
        }

        for (int i = 0; i < nodeButtons.Length; i++)
        {
            int index = i;
            if (nodeButtons[i] == null)
            {
                Debug.LogError($"MapScreen: Node Buttons element {i} is empty.");
                continue;
            }
            nodeButtons[i].onClick.AddListener(() => OnNodeClicked(index));
        }

        RefreshNodeStates();
    }

    void RefreshNodeStates()
    {
        int current = 0;
        if (RunState.Instance != null) current = RunState.Instance.currentMapNode;

        for (int i = 0; i < nodeButtons.Length; i++)
        {
            if (nodeButtons[i] == null) continue;
            nodeButtons[i].interactable = (i == current);
        }
    }

    void OnNodeClicked(int index)
    {
        if (index != RunState.Instance.currentMapNode) return;

        // Check what type of node this is!
        if (nodeTypes != null && index < nodeTypes.Length && nodeTypes[index] == MapNodeType.Repose)
        {
            Debug.Log($"<color=green>[MAP]</color> Loading Repose Site at Node {index}...");
            SceneFlow.LoadRepose();
        }
        else
        {
            Debug.Log($"<color=red>[MAP]</color> Loading Combat at Node {index}...");
            SceneFlow.LoadCombat();
        }
    }
}