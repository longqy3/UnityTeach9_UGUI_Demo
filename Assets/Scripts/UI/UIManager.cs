using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager
{
    //  还是单例模式
    private static UIManager instance = new UIManager();
    public static UIManager Instance => instance;
    //  存储面板的容量  这个有点新东西
    private Dictionary<string, BasePanel> panelDic = new Dictionary<string, BasePanel>();
    //  面板的父对象需要设置为Canvas,所以需要获得场景上的Canvas的Transform
    private Transform canvasTrans;

    private UIManager()
    {
        canvasTrans = GameObject.Find("Canvas").transform;
        //  加载场景时不能被删除
        GameObject.DontDestroyOnLoad(canvasTrans.gameObject);
    }

    //  显示面板
    public T ShowPanel<T>() where T : BasePanel
    {
        //  T必须继承BasePanel

        //  动态创建面板,设置父对象
        string panelName = typeof(T).Name;
        //  如果场景已经有这个面板就不需要再创建了  但感觉没什么用,怎么会重复调用这个方法的?
        if (panelDic.ContainsKey(panelName))
            return panelDic[panelName] as T;

        //Debug.Log("UI/" + panelName);
        GameObject panelObj = GameObject.Instantiate(Resources.Load<GameObject>("UI/" + panelName));
        panelObj.transform.SetParent(canvasTrans, false);

        //  然后就是得到对应的面板脚本 存储起来,方便后续获得它
        T panel = panelObj.GetComponent<T>();
        panelDic.Add(panelName, panel);
        //  调用显示自己的逻辑
        panel.ShowMe();

        return panel;
    }

    //  隐藏面板
    public void HidePanel<T>(bool isFade = true) where T : BasePanel
    {
        string panelName = typeof (T).Name;
        //  判断字典容器中有没有当前需要显示的面板
        if(panelDic.ContainsKey(panelName))
        {
            //  判断是否需要淡出效果
            if(isFade)
            {
                panelDic[panelName].HideMe(() =>
                {
                    //  淡出结束后 删除面板
                    GameObject.Destroy(panelDic[panelName].gameObject);
                    //  删除面板后还要从字典中移除  也就是字典存储的只是场上正在存在的面板
                    panelDic.Remove(panelName); 
                });
            }
            else
            {
                //  直接删除面板
                GameObject.Destroy(panelDic[panelName].gameObject);
                //  删除面板后还要从字典中移除  也就是字典存储的只是场上正在存在的面板
                panelDic.Remove(panelName);
            }
        }
    }

    //  获得面板
    public T GetPanel<T>() where T : BasePanel
    {
        string panleName = typeof(T).Name;
        if (panelDic.ContainsKey(panleName))
            return panelDic[panleName] as T;

        return null;
    }
}
