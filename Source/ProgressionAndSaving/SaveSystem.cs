using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public static class SaveSystem
{
    public static void SaveGame()
    {
        BinaryFormatter formatter = new BinaryFormatter();
        string path = Application.persistentDataPath + "/player.savess";
        FileStream stream = new FileStream(path, FileMode.Create);

        PackDataSaves data = new PackDataSaves();

        formatter.Serialize(stream, data);
        stream.Close();
    }

    public static PackDataSaves LoadGame()
    {
        string path = Application.persistentDataPath + "/player.savess";
        if (File.Exists(path))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);

            PackDataSaves data = formatter.Deserialize(stream) as PackDataSaves;
            stream.Close();

            return data;
        }
        else
        {
            Debug.LogError("Not found saves" + path);
            return null;
        }
    }
}
