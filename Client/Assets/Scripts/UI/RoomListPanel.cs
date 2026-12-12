using General.Protos;
using Google.Protobuf;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI
{
    public class RoomListPanel : BasePanel
    {
        // 账号文本
        private TMP_Text idText;
        // 战绩文本
        private TMP_Text scoreText;
        // 创建房间
        private Button createButton;
        // 刷新房间列表
        private Button reflashButton;
        // 列表容器
        private Transform content;
        // 房间那个预制体Room
        private GameObject roomObj;


        public override void OnInit()
        {
            skinPath = "RoomListPanel";
            layer = PanelManager.Layer.Panel;
        }

        public override void OnShow(params object[] args)
        {
            idText = skin.transform.Find("InfoPanel/IdText").GetComponent<TMP_Text>();
            scoreText = skin.transform.Find("InfoPanel/ScoreText").GetComponent<TMP_Text>();
            createButton = skin.transform.Find("CtrlPanel/CreateButton").GetComponent<Button>();
            reflashButton = skin.transform.Find("CtrlPanel/ReflashButton").GetComponent<Button>();
            content = skin.transform.Find("ListPanel/Scroll View/Viewport/Content");
            roomObj = skin.transform.Find("Room").gameObject;

            // 按钮事件
            createButton.onClick.AddListener(OnCreateClick);
            reflashButton.onClick.AddListener(OnReflashClick);

            // 不激活房间
            roomObj.SetActive(false);
            // 显示id
            idText.text = GameMain.id;

            // 协议监听
            NetManager.AddMsgListener(typeof(MsgGetAchieve).FullName, OnMsgGetAchieve);
            NetManager.AddMsgListener(typeof(MsgGetRoomList).FullName, OnMsgGetRoomList);
            NetManager.AddMsgListener(typeof(MsgCreateRoom).FullName, OnMsgCreateRoom);
            NetManager.AddMsgListener(typeof(MsgEnterRoom).FullName, OnMsgEnterRoom);
            // 发送查询
            MsgGetAchieve msgGetAchieve = new MsgGetAchieve();
            NetManager.Send(msgGetAchieve);
            MsgGetRoomList msgGetRoomList = new MsgGetRoomList();
            NetManager.Send(msgGetRoomList);
        }

        public override void OnClose()
        {
            NetManager.RemoveMsgListener(typeof(MsgGetAchieve).FullName, OnMsgGetAchieve);
            NetManager.RemoveMsgListener(typeof(MsgGetRoomList).FullName, OnMsgGetRoomList);
            NetManager.RemoveMsgListener(typeof(MsgCreateRoom).FullName, OnMsgCreateRoom);
            NetManager.RemoveMsgListener(typeof(MsgEnterRoom).FullName, OnMsgEnterRoom);
        }

        // 收到当前用户的战绩
        public void OnMsgGetAchieve(IMessage msgBase)
        {
            MsgGetAchieve msg = (MsgGetAchieve)msgBase;
            scoreText.text = $"{msg.Win} 胜 {msg.Lost} 负";
        }

        // 收到房间列表
        public void OnMsgGetRoomList(IMessage msgBase)
        {
            MsgGetRoomList msg = (MsgGetRoomList)msgBase;
            // 清除房间列表
            for (int i = content.childCount - 1; i >= 0; i--)
            {
                GameObject go = content.GetChild(i).gameObject;
                Destroy(go);
            }

            // 如果没有房间，就不处理
            if (msg.Rooms == null)
            {
                return;
            }

            for (int i = 0; i < msg.Rooms.Count; i++)
            {
                GenerateRoom(msg.Rooms[i]);
            }
        }

        // 创建一个房间单元
        public void GenerateRoom(RoomInfo roomInfo)
        {
            // 创建物体
            GameObject go = Instantiate(roomObj);
            go.transform.SetParent(content);
            go.SetActive(true);
            go.transform.localScale = Vector3.one;
            // 获取组件
            Transform trans = go.transform;
            TMP_Text roomIdText = trans.Find("IdText").GetComponent<TMP_Text>();
            TMP_Text roomCountText = trans.Find("CountText").GetComponent<TMP_Text>();
            TMP_Text roomStatusText = trans.Find("StatusText").GetComponent<TMP_Text>();
            Button joinButton = trans.Find("JoinButton").GetComponent<Button>();
            // 填充信息
            roomIdText.text = roomInfo.Id.ToString();
            roomCountText.text = roomInfo.Count.ToString();
            if (roomInfo.Status == 0)
            {
                roomStatusText.text = "准备中";
            }
            else
            {
                roomStatusText.text = "战斗中";
            }
            // 按钮事件
            joinButton.name = roomIdText.text;
            joinButton.onClick.AddListener(delegate ()
            {
                OnJoinClick(joinButton.name);               // 参数是按钮名字，即房间序号，客户端向服务端发MsgEnterRoom协议
            });
        }

        // 点击加入房间
        public void OnJoinClick(string idString)
        {
            MsgEnterRoom msg = new MsgEnterRoom();
            msg.Id = int.Parse(idString);
            NetManager.Send(msg);
        }

        // 点击新建房间
        public void OnCreateClick()
        {
            MsgCreateRoom msg = new MsgCreateRoom();
            NetManager.Send(msg);
        }

        // 点击刷新按钮
        public void OnReflashClick()
        {
            MsgGetRoomList msg = new MsgGetRoomList();
            NetManager.Send(msg);
        }

        // 收到进入房间的协议
        public void OnMsgEnterRoom(IMessage msgBase)
        {
            MsgEnterRoom msg = (MsgEnterRoom)msgBase;
            // 成功进入房间
            if (msg.Result == 0)
            {
                PanelManager.Open<RoomPanel>();
                Close();
            }
            // 进房间失败
            else
            {
                PanelManager.Open<TipPanel>("进房间失败");
            }
        }

        // 收到新建房间协议
        public void OnMsgCreateRoom(IMessage msgBase)
        {
            MsgCreateRoom msg = (MsgCreateRoom)msgBase;
            // 成功创建房间
            if (msg.Result == 0)
            {
                PanelManager.Open<TipPanel>("创建成功");
                PanelManager.Open<RoomPanel>();
                Close();
            }
            // 创建房间失败
            else
            {
                PanelManager.Open<TipPanel>("创建房间失败");
            }
        }
    }
}