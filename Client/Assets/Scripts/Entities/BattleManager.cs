using System.Collections.Generic;
using Client.Components;
using Client.UI;
using General.Protos;
using Google.Protobuf;
using UnityEngine;

namespace Client.Entities
{
    public static class BattleManager
    {
        // 战斗中的坦克
        public static Dictionary<string, BaseTank> tanks = new Dictionary<string, BaseTank>();           // 玩家id为键

        public static void Init()
        {
            // 添加监听
            NetManager.AddMsgListener(typeof(MsgEnterBattle).FullName, OnMsgEnterBattle);
            NetManager.AddMsgListener(typeof(MsgBattleResult).FullName, OnMsgBattleResult);
            NetManager.AddMsgListener(typeof(MsgLeaveBattle).FullName, OnMsgLeaveBattle);

            NetManager.AddMsgListener(typeof(MsgSyncTank).FullName, OnMsgSyncTank);
            NetManager.AddMsgListener(typeof(MsgFire).FullName, OnMsgFire);
            NetManager.AddMsgListener(typeof(MsgHit).FullName, OnMsgHit);
        }

        // 收到进入战斗协议
        public static void OnMsgEnterBattle(IMessage msgBase)
        {
            MsgEnterBattle msg = (MsgEnterBattle)msgBase;
            EnterBattle(msg);
        }

        // 开始战斗
        public static void EnterBattle(MsgEnterBattle msg)
        {
            // 重置
            Reset();
            // 关闭面板
            PanelManager.Close(typeof(RoomPanel).ToString());
            PanelManager.Close(typeof(ResultPanel).ToString());
            // 产生坦克
            for (int i = 0; i < msg.Tanks.Count; i++)
            {
                GenerateTank(msg.Tanks[i]);
            }
        }

        // 产生坦克
        public static void GenerateTank(TankInfo tankInfo)
        {
            string objName = $"Tanl_{tankInfo.Id}";
            GameObject tankObj = new GameObject(objName);
            // 添加坦克的组件
            BaseTank tank = null;
            if (tankInfo.Id == GameMain.id)
            {
                tank = tankObj.AddComponent<CtrlTank>();
                // 添加相机
                CameraFollow cf = tankObj.AddComponent<CameraFollow>();
            }
            else
            {
                tank = tankObj.AddComponent<SyncTank>();
            }

            // 设置属性
            tank.camp = tankInfo.Camp;
            tank.id = tankInfo.Id;
            tank.hp = tankInfo.Hp;

            // 设置初始位置和旋转的朝向
            Vector3 pos = new Vector3(tankInfo.X, tankInfo.Y, tankInfo.Z);
            Vector3 rot = new Vector3(tankInfo.Ex, tankInfo.Ey, tankInfo.Ez);
            tank.transform.position = pos;
            tank.transform.eulerAngles = rot;

            // 根据阵营，初始化坦克的预制体prefab
            if (tankInfo.Camp == 1)
            {
                tank.Init("tankPrefab");
            }
            else
            {
                tank.Init("tankPrefab2");
            }

            AddTank(tankInfo.Id, tank);
        }

        // 收到战斗结束协议
        public static void OnMsgBattleResult(IMessage msgBase)
        {
            MsgBattleResult msg = (MsgBattleResult)msgBase;
            // 判断显示胜利还是失败
            bool isWin = false;
            BaseTank tank = GetCtrlTank();
            if (tank != null && tank.camp == msg.WinCamp)
            {
                isWin = true;
            }
            // 显示结果页面
            PanelManager.Open<ResultPanel>(isWin);
        }

        // 收到玩家退出协议
        public static void OnMsgLeaveBattle(IMessage msgBase)
        {
            MsgLeaveBattle msg = (MsgLeaveBattle)msgBase;
            // 查找那个离开的坦克，然后删除
            BaseTank tank = GetTank(msg.Id);
            if (tank == null)
            {
                return;
            }
            // 删除坦克
            RemoveTank(msg.Id);
            MonoBehaviour.Destroy(tank.gameObject);
        }

        // 收到同步协议
        public static void OnMsgSyncTank(IMessage msgBase)
        {
            MsgSyncTank msg = (MsgSyncTank)msgBase;
            // 不同步自己
            if (msg.Id == GameMain.id)
            {
                return;
            }
            // 查找坦克
            SyncTank tank = (SyncTank)GetTank(msg.Id);
            if (tank == null)
            {
                return;
            }
            // 移动同步
            tank.SyncPos(msg);
        }

        // 收到开火协议
        public static void OnMsgFire(IMessage msgBase)
        {
            MsgFire msg = (MsgFire)msgBase;
            // 不同步自己
            if (msg.Id == GameMain.id)
            {
                return;
            }
            // 查找坦克
            SyncTank tank = (SyncTank)GetTank(msg.Id);
            if (tank == null)
            {
                return;
            }
            // 开火
            tank.SyncFire(msg);
        }

        // 收到击中协议
        public static void OnMsgHit(IMessage msgBase)
        {
            MsgHit msg = (MsgHit)msgBase;
            // 查找坦克
            BaseTank tank = GetTank(msg.TargetId);
            if (tank == null)
            {
                return;
            }
            // 被击中
            tank.Attacked(msg.Damage);
        }

        // 添加坦克
        public static void AddTank(string id, BaseTank tank)
        {
            tanks[id] = tank;
        }

        // 删除坦克
        public static void RemoveTank(string id)
        {
            tanks.Remove(id);
        }

        // 获取坦克
        public static BaseTank GetTank(string id)
        {
            if (tanks.ContainsKey(id))
            {
                return tanks[id];
            }
            return null;
        }

        // 获取玩家控制的坦克
        public static BaseTank GetCtrlTank()
        {
            return GetTank(GameMain.id);
        }

        // 重置战场
        public static void Reset()
        {
            // 场景
            foreach (BaseTank tank in tanks.Values)
            {
                MonoBehaviour.Destroy(tank.gameObject);
            }
            // 列表
            tanks.Clear();
        }
    }
}