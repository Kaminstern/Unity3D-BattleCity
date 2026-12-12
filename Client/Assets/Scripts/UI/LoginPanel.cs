using System.Collections;
using System.Collections.Generic;
using Client.Components;
using Client.Entities;
using General.Protos;
using Google.Protobuf;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI
{
    public class LoginPanel : BasePanel
    {
        // 账号输入框
        private TMP_InputField idInput;
        // 密码输入框
        private TMP_InputField pwInput;
        // 登录按钮
        private Button loginBtn;
        // 注册按钮
        private Button registerBtn;

        // 初始化
        public override void OnInit()
        {
            skinPath = "LoginPanel";
            layer = PanelManager.Layer.Panel;
        }
        // 显示
        public override void OnShow(params object[] args)
        {
            idInput = skin.transform.Find("IdInput").GetComponent<TMP_InputField>();
            pwInput = skin.transform.Find("PwInput").GetComponent<TMP_InputField>();
            loginBtn = skin.transform.Find("LoginBtn").GetComponent<Button>();
            registerBtn = skin.transform.Find("RegisterBtn").GetComponent<Button>();

            // 监听
            loginBtn.onClick.AddListener(OnLoginClick);
            registerBtn.onClick.AddListener(OnRegisterClick);

            // 网络协议监听
            NetManager.AddMsgListener(typeof(MsgLogin).FullName, OnMsgLogin);

            // 网络事件监听
            NetManager.AddEventListener(NetEvent.ConnectSucc, OnConnectSucc);
            NetManager.AddEventListener(NetEvent.ConnectFail, OnConnectFail);

            // 连接服务器
            NetManager.Connect("127.0.0.1", 8888);
        }

        // 关闭
        public override void OnClose()
        {
            // 网络协议监听
            NetManager.RemoveMsgListener(typeof(MsgLogin).FullName, OnMsgLogin);

            // 网络事件监听
            NetManager.RemoveEventListener(NetEvent.ConnectSucc, OnConnectSucc);
            NetManager.RemoveEventListener(NetEvent.ConnectFail, OnConnectFail);
        }

        // 按下登录按钮
        public void OnLoginClick()
        {
            // 账号密码为空
            if (idInput.text == "" || pwInput.text == "")
            {
                PanelManager.Open<TipPanel>("用户名和密码不能为空");
                return;
            }
            // 发送
            MsgLogin msgLogin = new MsgLogin();
            msgLogin.Id = idInput.text.Replace("\u200B", "");
            msgLogin.Pw = pwInput.text.Replace("\u200B", "");
            NetManager.Send(msgLogin);
        }

        // 按下注册按钮
        public void OnRegisterClick()
        {
            PanelManager.Open<RegisterPanel>();
        }

        // 收到登录协议结果
        public void OnMsgLogin(IMessage msgBase)
        {
            MsgLogin msg = (MsgLogin)msgBase;
            if (msg.Result == 0)
            {
                Debug.Log("登录成功");
                // // 进入游戏
                // // 添加坦克
                // GameObject tankObj = new GameObject("myTank");
                // CtrlTank ctrlTank = tankObj.AddComponent<CtrlTank>();
                // ctrlTank.Init("tankPrefab");
                // // 添加相机
                // tankObj.AddComponent<CameraFollow>();

                // 设置id
                GameMain.id = msg.Id;
                // 打开房间列表界面
                PanelManager.Open<RoomListPanel>();
                // 关闭登录界面
                Close();
            }
            else
            {
                PanelManager.Open<TipPanel>("登录失败");
            }
        }


        // 连接成功回调
        public void OnConnectSucc(string err)
        {
            Debug.Log("OnConnectSucc");
        }

        // 连接失败回调
        public void OnConnectFail(string err)
        {
            PanelManager.Open<TipPanel>(err);
        }
    }
}