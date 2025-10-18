using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoginPanel : BasePanel
{
    //  关联控件
    public InputField inputUN;
    public InputField inputPW;
    public Toggle togPW;
    public Toggle togAuto;
    public Button btnRe;
    public Button btnSure;

    public override void Init()
    {
        togPW.onValueChanged.AddListener((isOn) =>
        {
            if (!isOn)
            {
                togAuto.isOn = false;
            }
        });

        togAuto.onValueChanged.AddListener((isOn) =>
        {
            if(isOn)
            {
                togPW.isOn = true;
            }
        });

        btnRe.onClick.AddListener(() =>
        {
            //  隐藏自己
            UIManager.Instance.HidePanel<LoginPanel>();
            //  显示注册面板
            UIManager.Instance.ShowPanel<RegisterPanel>();
        });

        btnSure.onClick.AddListener(() =>
        {
            //  验证注册信息
            //  先判断是否合法
            if (inputUN.text.Length <= 6 || inputPW.text.Length <= 6)
            {
                TipPanel tipPanel = UIManager.Instance.ShowPanel<TipPanel>();
                tipPanel.ChangeInfo("用户名和密码必须都大于6位!");
                return;
            }

            //  再验证用户名和密码是否正确
            if(LoginMgr.Instance.CheckInfo(inputUN.text, inputPW.text))
            {
                //  登录成功
                //  记录登录数据
                LoginMgr.Instance.LoginData.userName = inputUN.text;
                LoginMgr.Instance.LoginData.password = inputPW.text;
                LoginMgr.Instance.LoginData.rememberPw = togPW.isOn;
                LoginMgr.Instance.LoginData.autoLogin = togAuto.isOn;
                LoginMgr.Instance.SaveLoginData();
                //  根据服务器信息来判断接下来显示什么面板
                if(LoginMgr.Instance.LoginData.frontServerID == 0)
                {
                    //  之前没选过的情况
                    UIManager.Instance.ShowPanel<ChooseServerPanel>();
                }
                else
                {
                    //  之前选过服务器的情况
                    UIManager.Instance.ShowPanel<ServerPanel>();
                }

                //  隐藏自己
                UIManager.Instance.HidePanel<LoginPanel>();

                //  将临时自动登录标记变为false,防止是从服务器面板返回的
                LoginMgr.Instance.tempReturn = false;
            }
            else
            {
                //  登录失败
                UIManager.Instance.ShowPanel<TipPanel>().ChangeInfo("用户名或密码错误!");
            }
        });
    }

    public override void ShowMe()
    {
        base.ShowMe();
        //  显示面板时,更新自己的数据
        togAuto.isOn = LoginMgr.Instance.LoginData.autoLogin;
        togPW.isOn = LoginMgr.Instance.LoginData.rememberPw;
        inputUN.text = LoginMgr.Instance.LoginData.userName;
        if(togPW.isOn)
        {
            inputPW.text = LoginMgr.Instance.LoginData.password;
        }
        if (togAuto.isOn && !LoginMgr.Instance.tempReturn)
        {
            //  自动登录勾选的逻辑
            //  没按确定键且正确通过账户验证,不会进行保存该按钮的,感觉没必要像视频一样验证账号了

            //  根据服务器信息来判断接下来显示什么面板
            if (LoginMgr.Instance.LoginData.frontServerID == 0)
            {
                //  之前没选过的情况
                UIManager.Instance.ShowPanel<ChooseServerPanel>();
            }
            else
            {
                //  之前选过服务器的情况
                UIManager.Instance.ShowPanel<ServerPanel>();
            }
            
            //  隐藏自己,并且不要淡入淡出效果
            UIManager.Instance.HidePanel<LoginPanel>(false);
        }

    }

    /// <summary>
    /// 提供给外部修改登录面板信息的方法
    /// </summary>
    /// <param name="username"></param>
    /// <param name="password"></param>
    public void SetInfo(string username, string password)
    {
        inputUN.text = username;
        inputPW.text = password;
    }
}
