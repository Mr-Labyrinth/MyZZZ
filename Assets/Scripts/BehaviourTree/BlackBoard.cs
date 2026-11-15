using UnityEngine;

[System.Serializable]
public struct BlackBoardData<T>
{
    public string key;
    public T value;
}

[System.Serializable]
public class BlackBoard : ScriptableObject
{
    public BlackBoardData<int>[] intData;
    public BlackBoardData<float>[] floatData;
    public BlackBoardData<bool>[] boolData;
    public BlackBoardData<string>[] stringData;
    public BlackBoardData<Vector3>[] vector3Data;
    
    public bool TryGetInt(string key, out int value)
    {
        return TryGetValueFromArray(intData, key, out value);
    }

    public bool TryGetFloat(string key, out float value)
    {
        return TryGetValueFromArray(floatData, key, out value);
    }

    public bool TryGetBool(string key, out bool value)
    {
        return TryGetValueFromArray(boolData, key, out value);
    }

    public bool TryGetString(string key, out string value)
    {
        return TryGetValueFromArray(stringData, key, out value);
    }

    public bool TryGetVector3(string key, out Vector3 value)
    {
        return TryGetValueFromArray(vector3Data, key, out value);
    }


    private bool TryGetValueFromArray<T>(BlackBoardData<T>[] dataArray, string key, out T value)
    {
        foreach (var data in dataArray)
        {
            if (data.key == key)
            {
                value = data.value;
                return true;
            }
        }
        value = default(T);
        return false;
    }

}
