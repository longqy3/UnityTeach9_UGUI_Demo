using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ServerLeftItem : MonoBehaviour
{
    public Button btnSelf;
    public Text textInfo;

    //  服务器区间
    private int beginIndex;
    private int endIndex;

    void Start()
    {
        btnSelf.onClick.AddListener(() =>
        {
            //  改变右边选服面板界面
            ChooseServerPanel chooseServerPanel = UIManager.Instance.GetPanel<ChooseServerPanel>();
            chooseServerPanel.UpdatePanel(beginIndex, endIndex);
        });
    }

    public void InitInfo(int beginIndex, int endIndex)
    {
        //  记录自己的区间
        this.beginIndex = beginIndex;
        this.endIndex = endIndex;

        textInfo.text = beginIndex + " - " + endIndex + "区";
    }
}
