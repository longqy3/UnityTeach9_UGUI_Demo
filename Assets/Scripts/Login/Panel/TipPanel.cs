using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TipPanel : BasePanel
{
    //  确定按钮
    public Button btnSure;
    //  提示内容
    public Text textInfo;
    public override void Init()
    {
        btnSure.onClick.AddListener(() =>
        {
            //  隐藏面板
            UIManager.Instance.HidePanel<TipPanel>();
        });
    }

    public void ChangeInfo(string info)
    {
        textInfo.text = info;
    }
}
