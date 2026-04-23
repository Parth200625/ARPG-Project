using UnityEngine;
using UnityEditor;

public class FindInventoryInHierarchy
{
    [MenuItem("Tools/Find Inventory Components In Hierarchy")]
    static void FindInventoryComponents()
    {
        MonoBehaviour[] allScripts = Object.FindObjectsOfType<MonoBehaviour>(true); // includes inactive

        Debug.Log("---- Inventory Components In Hierarchy ----");

        foreach (MonoBehaviour script in allScripts)
        {
            if (script == null) continue;

            string scriptName = script.GetType().Name;

            if (scriptName.ToLower().Contains("CharacterInventory"))
            {
                Debug.Log(
                    $"Found {scriptName} on {GetFullPath(script.transform)}",
                    script.gameObject
                );
            }
        }

        Debug.Log("---- Search Complete ----");
    }

    static string GetFullPath(Transform t)
    {
        string path = t.name;

        while (t.parent != null)
        {
            t = t.parent;
            path = t.name + "/" + path;
        }

        return path;
    }
}