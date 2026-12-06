using System.Collections;
using System.Collections.Generic;
using Client.Components;
using General.Protos;
using Google.Protobuf;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI
{
    public class RegisterPanel : BasePanel
    {
        // 账号输入框
        private TMP_InputField idInput;
        // 密码输入框
        private TMP_InputField pwInput;
        // 重复输入框
        private TMP_InputField repInput;
        // 注册按钮
        private Button registerBtn;
        // 关闭按钮
        private Button closeBtn;

        // 初始化
        public override void OnInit()
        {
            skinPath = "RegisterPanel";
            layer = PanelManager.Layer.Panel;
        }

        public override void OnShow(params object[] args)
        {
            idInput = skin.transform.Find("IdInput").GetComponent<TMP_InputField>();
            pwInput = skin.transform.Find("PwInput").GetComponent<TMP_InputField>();
            repInput = skin.transform.Find("RepInput").GetComponent<TMP_InputField>();
            registerBtn = skin.transform.Find("RegisterBtn").GetComponent<Button>();
            closeBtn = skin.transform.Find("CloseBtn").GetComponent<Button>();

            // 监听
            registerBtn.onClick.AddListener(OnRegisterClick);
            closeBtn.onClick.AddListener(OnCloseClick);

            // 网络协议监听
            NetManager.AddMsgListener(typeof(MsgRegister).FullName, OnMsgRegister);
        }

        public override void OnClose()
        {
            NetManager.RemoveMsgListener(typeof(MsgRegister).FullName, OnMsgRegister);
        }

        // 按下注册按钮
        public void OnRegisterClick()
        {
            // 账号密码为空
            if (idInput.text == "" || pwInput.text == "")
            {
                PanelManager.Open<TipPanel>("用户名和密码不能为空");
                return;
            }
            // 两次密码不同
            if (repInput.text != pwInput.text)
            {
                PanelManager.Open<TipPanel>("两次输入的密码不同");
                return;
            }
            // 发送
            MsgRegister msgReg = new MsgRegister();
            msgReg.Id = idInput.text.Replace("\u200B", "");
            msgReg.Pw = pwInput.text.Replace("\u200B", "");

            NetManager.Send(msgReg);
        }

        // 按下关闭按钮
        public void OnCloseClick()
        {
            Close();
        }

        // 收到注册协议结果
        public void OnMsgRegister(IMessage msgBase)
        {
            MsgRegister msg = (MsgRegister)msgBase;
            if (msg.Result == 0)
            {
                Debug.Log("注册成功");
                PanelManager.Open<TipPanel>("注册成功");
                Close();
            }
            else
            {
                PanelManager.Open<TipPanel>("注册失败");
            }
        }
    }
}