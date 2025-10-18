using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoginMgr 
{
    private static LoginMgr instance = new LoginMgr();
    public static LoginMgr Instance => instance;

    //  也是很经典的写法,封装一个私有数据类型,只能给外部用而不能改
    //  登录面板数据
    private LoginData loginData;
    public LoginData LoginData => loginData;

    //  注册数据
    private RegisterData registerData;
    public RegisterData RegisterData => registerData;

    //  服务器数据
    private List<ServerInfo> serverData;
    public List<ServerInfo> ServerData => serverData;

    //  临时改变自动登录的标记,用于在服务器面板中点击返回时,若此时自动登录是true能正常显示LoginPanel
    public bool tempReturn = false;

    private LoginMgr() 
    {
        //  通过Json管理器读取
        //  登录数据
        loginData = JsonMgr.Instance.LoadData<LoginData>("LoginData");

        //  注册数据
        registerData = JsonMgr.Instance.LoadData<RegisterData>("RegisterData");
            
        //  服务器数据
        serverData = JsonMgr.Instance.LoadData<List<ServerInfo>>("ServerInfo");
    }

    #region 登录相关
    //  给外部的存储登录数据
    public void SaveLoginData()
    {
        JsonMgr.Instance.SaveData(loginData, "LoginData");
    }
    #endregion

    //  清理用户信息,用于注册成功后
    public void ClearData()
    {
        loginData.autoLogin = false;
        loginData.rememberPw = false;
        loginData.frontServerID = 0;
    }

    #region 注册相关
    //  保存
    public void SaveRegisterData()
    {
        JsonMgr.Instance.SaveData(registerData, "RegisterData");
    }

    //  验证UN是否存在
    public bool RegisterUser(string username, string password)
    {
        //  先判断UN是否存在
        if(registerData.registerInfo.ContainsKey(username))
        {
            return false;
        }

        //  存储新用户
        registerData.registerInfo.Add(username, password);
        //  保存
        SaveRegisterData();
        return true;
    }

    //  判断UN和密码是否匹配
    public bool CheckInfo(string username, string password)
    {
        if (registerData.registerInfo.ContainsKey(username))
        {
            if(registerData.registerInfo[username] == password)
            {
                return true;
            }
        }

        //  不合法
        return false;
    }
    #endregion
}
