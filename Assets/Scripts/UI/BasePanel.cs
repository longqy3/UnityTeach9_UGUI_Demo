using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public abstract class BasePanel : MonoBehaviour
{
    //  主要功能:控制面板显隐,淡入淡出效果
    //  本次实践的面板效果都是 用时即创,用完即删 的效果,所以跟往常的不太一样
    //  是用预设体创建的


    //  淡入淡出组件
    private CanvasGroup canvasGroup;
    private float alphaSpeed = 10f;
    //  是否显隐
    private bool isShow;
    //  记录隐藏自己时执行的内容
    public UnityAction hideCallBack;

    protected virtual void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if(canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
    }

    protected virtual void Start()
    {
        Init();
    }

    public void Update()
    {
        //  淡入淡出效果
        if(isShow && canvasGroup.alpha < 1)
        {
            canvasGroup.alpha += Time.deltaTime * alphaSpeed;
            if (canvasGroup.alpha >= 1)
            {
                canvasGroup.alpha = 1;
            }
        }
        else if( !isShow)
        {
            canvasGroup.alpha -= Time.deltaTime * alphaSpeed;
            if (canvasGroup.alpha <= 0)
            {
                canvasGroup.alpha = 0;

                //  让管理器删除自己,这个又抛给管理器处理, 暂时不理解
                hideCallBack?.Invoke();
            }
        }
    }

    public virtual void ShowMe()
    {
        isShow = true;
        canvasGroup.alpha = 0;
    }

    /// <summary>
    /// 隐藏自己时做的事情
    /// </summary>
    public virtual void HideMe(UnityAction callback)
    {
        isShow = false;
        canvasGroup.alpha = 1;

        //  记录淡出时需要执行的方法
        hideCallBack = callback;
    }

    /// <summary>
    /// 给子类继承的用于初始化的方法
    /// </summary>
    public abstract void Init();
}
