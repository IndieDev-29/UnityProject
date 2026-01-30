using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoad]
public class SnapToGround
{
    static SnapToGround()
    {
        SceneView.duringSceneGui += OnSceneGUI;
    }

    static void OnSceneGUI(SceneView sceneView)
    {
        Event e = Event.current;

        if (e.type == EventType.KeyDown && e.keyCode == KeyCode.End)
        {
            SnapSelectedObjectsToGround();
            e.Use();
        }
    }

    [MenuItem("Tools/Snap Selected To Ground")]
    static void SnapSelectedObjectsToGround()
    {
        if (Selection.gameObjects.Length == 0)
        {
            Debug.LogWarning("No objects selected. Please select objects to snap to ground.");
            return;
        }

        foreach (GameObject go in Selection.gameObjects)
        {
            // Get renderer bounds FIRST (before disabling colliders)
            Bounds bounds = GetRendererBounds(go);

            // Disable colliders to avoid ray hitting the object itself
            Collider[] colliders = go.GetComponentsInChildren<Collider>();
            foreach (Collider col in colliders)
                col.enabled = false;

            // Start ray above the top of the rendered mesh
            Vector3 rayOrigin = bounds.center + Vector3.up * (bounds.extents.y + 0.1f);
            Ray ray = new Ray(rayOrigin, Vector3.down);

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity))
            {
                Undo.RecordObject(go.transform, "Snap To Ground");

                // Distance from pivot to visible bottom of mesh
                float pivotToBottom = go.transform.position.y - bounds.min.y;

                Vector3 newPosition = go.transform.position;
                newPosition.y = hit.point.y + pivotToBottom;
                go.transform.position = newPosition;
            }
            else
            {
                Debug.LogWarning($"Object '{go.name}' could not find ground below it.");
            }

            // Re-enable colliders
            foreach (Collider col in colliders)
                col.enabled = true;
        }

        Debug.Log("Snapped selected objects to ground.");
    }

    static Bounds GetRendererBounds(GameObject go)
    {
        Renderer[] renderers = go.GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
            return new Bounds(go.transform.position, Vector3.zero);

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        return bounds;
    }
}
