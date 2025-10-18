using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RegisterPanel : BasePanel
{
    public Button btnCancel;
    public Button btnSure;
    public InputField inputUN;
    public InputField inputPW;
    public override void Init()
    {
        btnCancel.onClick.AddListener(() =>
        {
            //  隐藏自己
            UIManager.Instance.HidePanel<RegisterPanel>();
            //  显示主面板
            UIManager.Instance.ShowPanel<LoginPanel>();
        });

        btnSure.onClick.AddListener(() =>
        {
            //  先判断是否合法
            if(inputUN.text.Length <= 6 || inputPW.text.Length <= 6)
            {
                TipPanel tipPanel = UIManager.Instance.ShowPanel<TipPanel>();
                tipPanel.ChangeInfo("用户名和密码必须都大于6位!");
                return;
            }

            //  再进行注册逻辑判断
            if (LoginMgr.Instance.RegisterUser(inputUN.text, inputPW.text))
            {
                //  清理一下上一次保留的用户信息
                LoginMgr.Instance.ClearData();

                //  注册成功
                //  显示登录面板
                LoginPanel loginPanel = UIManager.Instance.ShowPanel<LoginPanel>();
                //  更新登录面板信息,便捷一点
                loginPanel.SetInfo(inputUN.text, inputPW.text);

                //  隐藏自己
                //  这种写法的隐藏面板都是删除的,好像都要放在后面写,不然逻辑可能不会被执行?
                //  记起来了,后面的内容同一帧内还是可以执行的,Destroy()是标记状态,在帧末尾才被销毁,立即销毁的是DestroyImmediate()
                UIManager.Instance.HidePanel<RegisterPanel>();
            }
            else
            {
                //  注册失败
                //  用户名已存在
                TipPanel tipPanel = UIManager.Instance.ShowPanel<TipPanel>();
                tipPanel.ChangeInfo("用户名已存在!");

                //  感觉没必要清空,可能用户可以添加或删除部分字符就可以使用了
            }            
        });
    }
}
