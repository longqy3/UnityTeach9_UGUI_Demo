using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

public class ServerRightItem : MonoBehaviour
{
    public Button btnSelf;
    public Image imgNew;
    public Image imgState;
    //  名字
    public Text textName;

    //  当前按钮 代表哪个服务器  之后要用到其中的数据
    public ServerInfo nowServerInfo;

    private void Start()
    {
        btnSelf.onClick.AddListener(() =>
        {
            //  记录当前选择的面板id
            LoginMgr.Instance.LoginData.frontServerID = nowServerInfo.id;

            //  隐藏该面板
            UIManager.Instance.HidePanel<ChooseServerPanel>();
            //  显示选中服务器面板
            UIManager.Instance.ShowPanel<ServerPanel>();
        });
    }

    //  初始化信息方法
    public void InitInfo(ServerInfo info)
    {
        nowServerInfo = info;
        textName.text = info.id + "区  " + info.name;
        imgNew.gameObject.SetActive(info.isNew);
        //  状态
        //  一开始先激活,后面直接改图标
        imgState.gameObject.SetActive(true);
        //  获得图集
        SpriteAtlas sa = Resources.Load<SpriteAtlas>("Login");
        switch(info.state)
        {
            case 0://无
                imgState.gameObject.SetActive(false);
                break;
            case 1://流畅
                imgState.sprite = sa.GetSprite("ui_DL_liuchang_01");
                break;
            case 2://繁忙
                imgState.sprite = sa.GetSprite("ui_DL_fanhua_01");
                break;
            case 3://火爆
                imgState.sprite = sa.GetSprite("ui_DL_huobao_01");
                break;
            case 4://维护
                imgState.sprite = sa.GetSprite("ui_DL_weihu_01");
                break;
        }
    }
}
