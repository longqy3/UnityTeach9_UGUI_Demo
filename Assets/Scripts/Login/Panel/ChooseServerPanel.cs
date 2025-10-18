using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

public class ChooseServerPanel : BasePanel
{
    //  左右两个滚动视图
    public ScrollRect svLeft;
    public ScrollRect svRight;
    //  上一次登录的记录
    public Text textName;
    public Image imgState;
    //  当前选择的区间范围
    public Text textRange;
    //  存储右侧的各服务器选项
    private List<GameObject> itemList = new List<GameObject>();
    

    public override void Init()
    {
        //  这个必须写在这里,从在外面写会因为过早调用LoginMgr而报错,因为此时它还没开始创建
        //  接收从Json读取来的服务器数据
        List<ServerInfo> serverList = LoginMgr.Instance.ServerData;

        //  动态创建左侧按钮
        //  只适用于正整数,能不进行类型转换的情况下向上取整
        int num = (serverList.Count + 5 - 1) / 5;
        for (int i = 0; i < num; i++)
        {
            //  动态创建预设体
            GameObject item = Instantiate(Resources.Load<GameObject>("UI/ServerLeftItem"));
            item.transform.SetParent(svLeft.content, false);
            //  初始化
            ServerLeftItem serverLeft = item.GetComponent<ServerLeftItem>();
            int beginIndex = i * 5 + 1;
            int endIndex = (i + 1) * 5;
            if(endIndex >  serverList.Count)
                endIndex = serverList.Count;
            serverLeft.InitInfo(beginIndex, endIndex);
        }
    }

    //  显示时更新一些基础信息:上次登录的信息,右侧默认选项
    public override void ShowMe()
    {
        base.ShowMe();
        //  显示上一次登录信息
        int id = LoginMgr.Instance.LoginData.frontServerID;
        if(id <= 0)
        {
            textName.text = "       无记录";
            imgState.gameObject.SetActive(false);
            //  更新当前选区内容
            UpdatePanel(1, 5 > LoginMgr.Instance.ServerData.Count ? LoginMgr.Instance.ServerData.Count : 5);
        }
        else
        {
            ServerInfo info = LoginMgr.Instance.ServerData[id - 1];
            textName.text = id + "区    " + info.name;
            //  状态
            //  一开始先激活,后面直接改图标
            imgState.gameObject.SetActive(true);
            //  获得图集
            SpriteAtlas sa = Resources.Load<SpriteAtlas>("Login");
            switch (info.state)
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
            //  更新当前选区内容
            int num = id / 5;
            if(id % 5 > 0)
            {
                UpdatePanel(num * 5 + 1, (num + 1) * 5);
            }
            else
            {
                UpdatePanel((num - 1) * 5 + 1, num * 5);
            }
            
        }

        //  更新当前选区内容
        //  优化一下,根据当前选区的内容来显示右侧具体服务器
        //UpdatePanel(1, 5 > LoginMgr.Instance.ServerData.Count ?  LoginMgr.Instance.ServerData.Count : 5);
    }

    //  给外部提供更新右侧服务器内容的方法
    public void UpdatePanel(int beginIndex, int endIndex)
    {
        //  第一步:更新区间范围显示
        textRange.text = "服务器 " + beginIndex + " - " + endIndex;

        //  第二步:删除之前的对象
        for(int i = 0; i < itemList.Count; i++)
        {
            Destroy(itemList[i]);
        }
        //  删除完后一定要清空列表,因为Destroy不是立即删除的,又忘了!!!
        itemList.Clear();

        //  第三步:创建新的服务器按钮
        for(int i = beginIndex; i <= endIndex; i++)
        {
            GameObject serverItem = Instantiate(Resources.Load<GameObject>("UI/ServerRightItem"));
            serverItem.transform.SetParent(svRight.content, false);
            //  获取脚本,存储的按钮信息
            ServerRightItem rightItem = serverItem.GetComponent<ServerRightItem>();
            ServerInfo serverInfo = LoginMgr.Instance.ServerData[i - 1];
            //  最后初始化按钮信息
            rightItem.InitInfo(serverInfo);

            //  创建完后要加到List里
            itemList.Add(serverItem);
        }
    }
}
