using UnityEngine;

public interface ISerializer
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Serialize(ScriptableObject scriptableObject);

    // Update is called once per frame
    void Deserialize(ScriptableObject scriptableObject);
}