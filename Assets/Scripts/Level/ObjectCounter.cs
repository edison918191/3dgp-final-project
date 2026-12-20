using UnityEngine;

public class ObjectCounter : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        print(GetTotalGameObjectCount());
    }

    public int GetTotalGameObjectCount()
    {
        // Includes both active and inactive GameObjects across all loaded scenes
        GameObject[] allObjects = FindObjectsByType<GameObject>(
            FindObjectsInactive.Include
        );

        return allObjects.Length;
    }
}
