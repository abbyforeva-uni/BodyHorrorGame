using UnityEngine;
using UnityEngine.UI;

public class MapScreen : MonoBehaviour
{
    [Header("Assign in order: Node 1, Node 2, etc.")]
    public Button[] nodeButtons;

    void Awake()
    {
        if (nodeButtons == null || nodeButtons.Length == 0)
        {
            Debug.LogError("MapScreen: The Node Buttons array is empty! Drag your buttons into the Inspector.");
            return;
        }

        // Wire them up
        for (int i = 0; i < nodeButtons.Length; i++)
        {
            int index = i;
            if (nodeButtons[i] == null)
            {
                Debug.LogError($"MapScreen: Node Buttons element {i} is empty (None). Please assign the button.");
                continue;
            }
            nodeButtons[i].onClick.AddListener(() => OnNodeClicked(index));
        }

        RefreshNodeStates();
    }

    void RefreshNodeStates()
    {
        int current = 0;
        if (RunState.Instance != null)
        {
            current = RunState.Instance.currentMapNode;
        }
        else
        {
            Debug.LogWarning("MapScreen: RunState is null! Did you start from the Start scene? Defaulting to node 0.");
        }

        for (int i = 0; i < nodeButtons.Length; i++)
        {
            if (nodeButtons[i] == null) continue;

            // Only the current node is clickable
            nodeButtons[i].interactable = (i == current);
        }
    }

    void OnNodeClicked(int index)
    {
        Debug.Log($"MapScreen: Clicked node {index}. Attempting to load Combat...");
        SceneFlow.LoadCombat();
    }
}