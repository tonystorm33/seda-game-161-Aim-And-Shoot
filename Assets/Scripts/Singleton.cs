using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 泛型单例
/// </summary>
public class Singleton<T> where T : new()
{
    private static T instance;

    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new T();
            }
            return instance;
        }
    }

    public static bool IsInitialized
    {
        get { return instance != null; }
    }
}

/// <summary>
/// MonoBehaviour 泛型单例，场景中必须有该单例对象
/// </summary>
public class SingletonMono<T> : BaseBehavior where T : SingletonMono<T>
{
    private static T instance;

    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                // 查找场景中的存在
                instance = FindObjectOfType<T>();
            }
            return instance;
        }
    }

    public static bool IsInitialized
    {
        get { return instance != null; }
    }
}

/// <summary>
/// MonoBehaviour 泛型单例，场景没有对象时自动创建，添加
/// </summary>
public class SingletonAutoMono<T> : BaseBehavior where T : SingletonAutoMono<T>
{
    private static T instance;

    public static T Instance
    {
        get{
            if(instance == null)
            {
                // 查找场景中的存在
                instance = FindObjectOfType<T>();
                if(instance==null)
                {
                    GameObject obj = new GameObject();
                    instance = obj.AddComponent<T>();
                    obj.name = instance.GetType().ToString();
                }           
            }
            return instance;       
        }
    }

    public static bool IsInitialized
    {
        get{return instance!=null;}
    }
}
