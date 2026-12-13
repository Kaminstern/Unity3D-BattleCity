using General.Protos;
using Google.Protobuf;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI
{
    public class RoomPanel : BasePanel
    {
        // 开战按钮
        private Button startButton;
        // 退出按钮
        private Button closeButton;
        // 列表容器
        private Transform content;
        // 玩家信息
        private GameObject playerObj;

        public override void OnInit()
        {
            skinPath = "RoomPanel";
            layer = PanelManager.Layer.Panel;
        }

        public override void OnShow(params object[] args)
        {
            startButton = skin.transform.Find("CtrlPanel/StartButton").GetComponent<Button>();
            closeButton = skin.transform.Find("CtrlPanel/CloseButton").GetComponent<Button>();
            content = skin.transform.Find("ListPanel/Scroll View/Viewport/Content");
            playerObj = skin.transform.Find("Player").gameObject;
            // 不激活玩家信息
            playerObj.SetActive(false);
            // 按钮事件
            startButton.onClick.AddListener(OnStartClick);
            closeButton.onClick.AddListener(OnCloseClick);

            // 协议监听
            NetManager.AddMsgListener(typeof(MsgGetRoomInfo).FullName, OnMsgGetRoomInfo);
            NetManager.AddMsgListener(typeof(MsgLeaveRoom).FullName, OnMsgLeaveRoom);
            NetManager.AddMsgListener(typeof(MsgStartBattle).FullName, OnMsgStartBattle);

            // 发送查询
            MsgGetRoomInfo msg = new MsgGetRoomInfo();
            NetManager.Send(msg);
        }


        public override void OnClose()
        {
            // 协议监听
            NetManager.RemoveMsgListener(typeof(MsgGetRoomInfo).FullName, OnMsgGetRoomInfo);
            NetManager.RemoveMsgListener(typeof(MsgLeaveRoom).FullName, OnMsgLeaveRoom);
            NetManager.RemoveMsgListener(typeof(MsgStartBattle).FullName, OnMsgStartBattle);
        }

        // 收到玩家列表协议
        public void OnMsgGetRoomInfo(IMessage msgBase)
        {
            MsgGetRoomInfo msg = (MsgGetRoomInfo)msgBase;
            // 情况玩家列表
            for (int i = content.childCount - 1; i >= 0; i--)
            {
                GameObject go = content.GetChild(i).gameObject;
                Destroy(go);
            }
            // 重新生成
            if (msg.Players == null)
            {
                return;
            }
            for (int i = 0; i < msg.Players.Count; i++)
            {
                GeneratePlayerInfo(msg.Players[i]);
            }
        }

        // 创建一个玩家信息单元
        public void GeneratePlayerInfo(PlayerInfo playerInfo)
        {
            // 创建物体
            GameObject go = Instantiate(playerObj);
            go.transform.SetParent(content);
            go.transform.localScale = Vector3.one;
            go.SetActive(true);

            // 获取组件
            Transform trans = go.transform;
            TMP_Text idText = trans.transform.Find("IdText").GetComponent<TMP_Text>();
            TMP_Text campText = trans.transform.Find("CampText").GetComponent<TMP_Text>();
            TMP_Text scoreText = trans.transform.Find("ScoreText").GetComponent<TMP_Text>();
            // 填充信息
            idText.text = playerInfo.Id;
            if (playerInfo.Camp == 1)
            {
                campText.text = "红";
            }
            else
            {
                campText.text = "蓝";
            }

            // 房主在阵营后加一个感叹号
            if (playerInfo.IsOwner == 1)
            {
                campText.text += "！";
            }
            scoreText.text = $"{playerInfo.Win} 胜 {playerInfo.Lost} 负";
        }

        // 点击退出按钮
        public void OnCloseClick()
        {
            MsgLeaveRoom msg = new MsgLeaveRoom();
            NetManager.Send(msg);
        }

        // 点击开战按钮
        public void OnStartClick()
        {
            MsgStartBattle msg = new MsgStartBattle();
            NetManager.Send(msg);
        }

        // 收到退出房间协议
        public void OnMsgLeaveRoom(IMessage msgBase)
        {
            MsgLeaveRoom msg = (MsgLeaveRoom)msgBase;
            // 成功退出房间
            if (msg.Result == 0)
            {
                PanelManager.Open<TipPanel>("退出房间");
                PanelManager.Open<RoomListPanel>();
                Close();
            }
            else
            {
                PanelManager.Open<TipPanel>("退出房间失败");
            }
        }

        // 收到开战
        public void OnMsgStartBattle(IMessage msgBase)
        {
            MsgStartBattle msg = (MsgStartBattle)msgBase;
            Debug.Log($"收到了开始的消息 {msg.Result}");
            // 开战
            if (msg.Result == 0)
            {
                Debug.Log("收到了开战消息");
                Close();
            }
            else
            {
                PanelManager.Open<TipPanel>("开战失败！两队至少需要一名玩家，只有队长可以开始战斗！");
            }
        }
    }
}