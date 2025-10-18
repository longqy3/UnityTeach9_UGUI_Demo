using LitJson;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public enum JsonType
{
    JsonUtility,
    LitJson
}
public class JsonMgr 
{
    private static JsonMgr instance = new JsonMgr();
    public static JsonMgr Instance => instance;

    private JsonMgr() { }

    /// <summary>
    /// 默认用LitJson,需要用JsonUtility就传枚举
    /// </summary>
    /// <param name="data">目标数据</param>
    /// <param name="fileName">文件名</param>
    /// <param name="type"></param>
    //  这里小写的object才是用System的Object,大写用的是Unity的,搞忘了,不需要加命名空间前缀

    public void SaveData(object data, string fileName, JsonType type = JsonType.LitJson)
    {
        string jsonStr = "";
        string path = Application.persistentDataPath + "/" + fileName + ".json";
        switch (type)
        {
            case JsonType.JsonUtility:
                jsonStr = JsonUtility.ToJson(data);
                break;
            case JsonType.LitJson:
                jsonStr = JsonMapper.ToJson(data);
                break;
        }
        File.WriteAllText(path, jsonStr);

        Debug.Log(path);
    }

    /// <summary>
    /// 默认还是用LitJson的方法读取Json文件
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="fileName">文件名</param>
    /// <param name="type"></param>
    /// <returns></returns>
    public T LoadData<T>(string fileName,  JsonType type = JsonType.LitJson) where T : new()
    {
        string path = Application.streamingAssetsPath + "/" + fileName + ".json";
        //  首先需要判断的是stramingAssets的文件里是否有这个文件,因为有可能是游戏一开始就读取的,还没有persistentDataPath这个路径的文件
        if (!File.Exists(path))
        {
            path = Application.persistentDataPath + "/" + fileName + ".json";
            //  如果还没有就返回一个默认对象
            if (!File.Exists(path))
            {
                return new T();
            }
        }

        //  反序列化
        T data = new T();
        string jsonStr = File.ReadAllText(path);
        switch (type)
        {
            case JsonType.JsonUtility:
                data = JsonUtility.FromJson<T>(jsonStr);
                break;
            case JsonType.LitJson:
                data = JsonMapper.ToObject<T>(jsonStr);
                break;
        }
        return data;

    }
}
