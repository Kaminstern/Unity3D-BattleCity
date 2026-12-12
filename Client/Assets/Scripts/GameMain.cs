using Client.Entities;
using Client.UI;
using General.Protos;
using Google.Protobuf;
using Unity.VisualScripting;
using UnityEngine;

namespace Client
{
    public class GameMain : MonoBehaviour
    {
        // 记录玩家id
        public static string id = "";

        public void Start()
        {
            // 网络监听
            NetManager.AddEventListener(NetEvent.Cloas, OnConnectClose);
            NetManager.AddMsgListener(typeof(MsgKick).FullName, OnMsgKick);
            // 初始化
            PanelManager.Init();
            BattleManager.Init();
            // 打开登录面板
            PanelManager.Open<LoginPanel>();
        }

        public void Update()
        {
            NetManager.Update();
        }

        // 关闭连接
        public void OnConnectClose(string err)
        {
            Debug.Log("断开连接");
        }

        // 被踢下线
        public void OnMsgKick(IMessage msgBase)
        {
            PanelManager.Open<TipPanel>("被踢下线");
        }
    }
}