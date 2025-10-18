using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ServerPanel : BasePanel
{
    public Button btnBack;
    public Button btnChange;
    public Button btnStart;
    public Text textName;

    public override void Init()
    {
        //  返回按钮
        btnBack.onClick.AddListener(() =>
        {
            LoginMgr.Instance.tempReturn = true;
            UIManager.Instance.HidePanel<ServerPanel>();
            UIManager.Instance.ShowPanel<LoginPanel>();
        });
        //  更换服务器按钮
        btnChange.onClick.AddListener(() =>
        {
            //  显示服务器面板
            UIManager.Instance.ShowPanel<ChooseServerPanel>();
            //  隐藏
            UIManager.Instance.HidePanel<ServerPanel>();
        });
        //  开始按钮
        btnStart.onClick.AddListener(() =>
        {
            //  由于过场景的时候Canvas不会被移除,所以下面的面板要自己删除
            UIManager.Instance.HidePanel<ServerPanel>();
            UIManager.Instance.HidePanel<LoginBKPanel>();

            //  再保存一遍数据,主要是保存服务器ID
            LoginMgr.Instance.SaveLoginData();

            //  切换场景
            SceneManager.LoadScene("GameScene");
        });

    }

    public override void ShowMe()
    {
        base.ShowMe();

        //  显示该面板时需要更新为 上一次选中的面板信息
        int id = LoginMgr.Instance.LoginData.frontServerID;
        if (id <= 0)
        {
            textName.text = "无记录";
        }
        else
        {
            ServerInfo info = LoginMgr.Instance.ServerData[id - 1];
            textName.text = info.id + "区 " + info.name;
        }
    }
}
