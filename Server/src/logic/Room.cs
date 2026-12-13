using System.Xml.Serialization;
using General.Protos;
using Google.Protobuf;

namespace Server;

public enum Status
{
    PREPARE = 0,        // 准备中
    FIGHT = 1,          // 战斗中
}

public class Room
{
    // id
    public int id = 0;
    // 最大玩家数
    public int maxPlayer = 6;
    // 玩家列表，玩家id作为索引，true表示玩家在房间中
    public Dictionary<string, bool> playerIds = new Dictionary<string, bool>();
    // 房主id
    public string ownerId = "";
    // 状态
    public Status status = Status.PREPARE;

    // 出生点位置配置
    public static float[,,] birthConfig = new float[2, 3, 6]
    {
        {// 阵营1出生点
            {-85.8f, 10f, -33.8f, 0, 24.9f, 0f},
            {-49.9f, 10f, -61.4f, 0, 21.4f, 0f},
            {-6.2f, 10f, -70.7f, 0, 21.9f, 0f},
        },
        {// 阵营2出生点
            {150f, 10f, 178.9f, 0, -156.8f, 0f},
            {105f, 10f, 216.5f, 0, -156.8f, 0f},
            {52.0f, 10f, 239.2f, 0, -156.8f, 0f},
        }
    };

    // 上一次判断结果的时间
    private long lastJudgTime = 0;

    // 定时更新
    public void Update()
    {
        // 状态判断
        if (status != Status.FIGHT)  // 不在战斗中，直接返回
        {
            return;
        }
        // 时间判断
        if (Environment.TickCount64 - lastJudgTime < 10f)
        {
            return;
        }
        lastJudgTime = Environment.TickCount64;
        // 胜负判断
        int winCamp = Judgment();
        // 未分出胜负
        if (winCamp == 0)
        {
            return;
        }
        status = Status.PREPARE;
        foreach (string id in playerIds.Keys)
        {
            Player player = PlayerManager.GetPlayer(id);
            if (player.camp == winCamp)
            {
                player.data.Win++;
            }
            else
            {
                player.data.Lost++;
            }
        }
        // 发送结果
        MsgBattleResult msg = new MsgBattleResult();
        msg.WinCamp = winCamp;                  // 客户端根据camp决定打开胜利还是失败的提示
        Broadcast(msg);
    }

    // 初始化位置
    private void SetBirthPos(Player player, int index)
    {
        int camp = player.camp;
        player.x = birthConfig[camp - 1, index, 0];
        player.y = birthConfig[camp - 1, index, 1];
        player.z = birthConfig[camp - 1, index, 2];
        player.ex = birthConfig[camp - 1, index, 3];
        player.ey = birthConfig[camp - 1, index, 4];
        player.ez = birthConfig[camp - 1, index, 5];
    }

    // 重置玩家战斗属性
    private void ResetPlayers()
    {
        // 位置和旋转
        int count1 = 0;
        int count2 = 0;
        foreach (string id in playerIds.Keys)
        {
            Player player = PlayerManager.GetPlayer(id);
            if (player.camp == 1)
            {
                SetBirthPos(player, count1);         // 先计算了，再++，count从0开始
                count1++;
            }
            else
            {
                SetBirthPos(player, count2);
                count2++;
            }
            // 设置生命值
            player.hp = 100;
        }
    }

    // 将玩家数据转换为TankInfo
    public TankInfo PlayerToTankInfo(Player player)
    {
        return new TankInfo
        {
            Camp = player.camp,
            Id = player.id,
            Hp = player.hp,
            X = player.x,
            Y = player.y,
            Z = player.z,
            Ex = player.ex,
            Ey = player.ey,
            Ez = player.ez,
        };
    }

    // 玩家操控的坦克是否死亡
    public bool IsDie(Player player)
    {
        return player.hp <= 0;
    }

    // 开战
    public bool StartBattle()
    {
        if (!CanStartBattle())
        {
            return false;
        }

        status = Status.FIGHT;
        ResetPlayers();

        // 返回数据
        MsgEnterBattle msg = new MsgEnterBattle();
        msg.MapId = 1;
        foreach (string id in playerIds.Keys)
        {
            Player player = PlayerManager.GetPlayer(id);
            msg.Tanks.Add(PlayerToTankInfo(player));
        }
        Console.WriteLine($"[Battle] broadcast MsgEnterBattle, playerCount={playerIds.Count}");
        Broadcast(msg);
        Console.WriteLine("[Battle] broadcast done");
        return true;
    }

    // 能否开战
    public bool CanStartBattle()
    {
        // 已经战斗状态
        if (status != Status.PREPARE)
        {
            return false;
        }
        // 统计每个阵营的玩家数
        int count1 = 0;
        int count2 = 0;
        foreach (string id in playerIds.Keys)
        {
            Player player = PlayerManager.GetPlayer(id);
            if (player.camp == 1)
            {
                count1++;
            }
            else
            {
                count2++;
            }
        }
        // 每个阵营至少一名玩家
        if (count1 < 1 || count2 < 1)
        {
            return false;
        }
        return true;
    }

    // 胜负判断
    public int Judgment()
    {
        // 存活人数
        int count1 = 0;
        int count2 = 0;
        foreach (string id in playerIds.Keys)
        {
            Player player = PlayerManager.GetPlayer(id);
            if (!IsDie(player))
            {
                if (player.camp == 1)
                {
                    count1++;
                }
                if (player.camp == 2)
                {
                    count2++;
                }
            }
        }

        // 判断存活人数
        if (count1 <= 0)
        {
            return 2;
        }
        else if (count2 <= 0)
        {
            return 1;
        }
        else
        {
            return 0;
        }
    }

    // 添加玩家
    public bool AddPlayer(string id)
    {
        Player player = PlayerManager.GetPlayer(id);
        if (player == null)
        {
            Console.WriteLine("room.AddPlayer fail, player is null");
            return false;
        }
        // 房间人数
        if (playerIds.Count >= maxPlayer)
        {
            Console.WriteLine("room.AddPlayer fail, reach maxPlayer");
            return false;
        }
        // 准备状态才能加入
        if (status != Status.PREPARE)
        {
            Console.WriteLine("room.AddPlayer fail, not PREPARE");
            return false;
        }
        // 已经在房间里了
        if (playerIds.ContainsKey(id))
        {
            Console.WriteLine("room.AddPlayer fail, already in this room");
            return false;
        }
        // 加入列表
        playerIds[id] = true;
        // 设置玩家数据
        player.camp = SwitchCamp();
        player.roomId = this.id;
        // 设置房主
        if (ownerId == "")
        {
            ownerId = player.id;
        }

        //广播
        Broadcast(ToMsg());
        return true;
    }

    // 删除玩家
    public bool RemovePlayer(string id)
    {
        // 获取玩家
        Player player = PlayerManager.GetPlayer(id);
        if (player == null)
        {
            Console.WriteLine("room.RemovePlayer fail, player is null");
            return false;
        }
        if (!playerIds.ContainsKey(id))
        {
            Console.WriteLine("room.RemovePlayer fail, not in this room");
            return false;
        }
        // 删除列表
        playerIds.Remove(id);
        // 设置玩家数据
        player.camp = 0;
        player.roomId = -1;
        // 设置房主
        if (isOwner(player))
        {
            ownerId = SwitchOwner();
        }

        // 战斗状态中玩家掉线，OnDisconnect的时候也会执行RemovePlayer
        if (status == Status.FIGHT)
        {
            player.data.Lost++;             // 防止玩家快输掉时拔线，只要战斗中退出，视为输掉比赛
            MsgLeaveBattle msg = new MsgLeaveBattle();
            msg.Id = player.id;
            Broadcast(msg);
        }

        // 房间为空
        if (playerIds.Count == 0)
        {
            RoomManager.RemoveRoom(this.id);
        }
        // 广播
        Broadcast(ToMsg());
        return true;
    }

    // 选择阵营
    public int SwitchCamp()
    {
        // 计数
        int count1 = 0;
        int count2 = 0;
        foreach (string id in playerIds.Keys)
        {
            Player player = PlayerManager.GetPlayer(id);
            if (player.camp == 1)
            {
                count1++;
            }
            if (player.camp == 2)
            {
                count2++;
            }
        }

        // 自动选择人少的阵营，作为新加入玩家的阵营
        if (count1 <= count2)
        {
            return 1;
        }
        else
        {
            return 2;
        }
    }

    // 当前玩家是否是房主
    public bool isOwner(Player player)
    {
        return player.id == ownerId;
    }

    // 选择房主
    public string SwitchOwner()
    {
        // 选择第一个玩家作为房主
        foreach (string id in playerIds.Keys)
        {
            return id;
        }
        // 房间没人
        return "";
    }

    // 广播消息
    public void Broadcast(IMessage msg)
    {
        foreach (string id in playerIds.Keys)
        {
            Player player = PlayerManager.GetPlayer(id);
            Console.WriteLine($"[Battle] send MsgEnterBattle to {id}, player={(player != null)}");
            player.Send(msg);
        }
    }

    // 生成MsgGetRoomInfo协议
    public IMessage ToMsg()
    {
        MsgGetRoomInfo msg = new MsgGetRoomInfo();
        foreach (string id in playerIds.Keys)
        {
            Player player = PlayerManager.GetPlayer(id);
            // 赋值
            PlayerInfo playerInfo = new PlayerInfo
            {
                Id = player.id,
                Camp = player.camp,
                Win = player.data.Win,
                Lost = player.data.Lost,
                IsOwner = 0
            };
            if (isOwner(player))
            {
                playerInfo.IsOwner = 1;
            }
            msg.Players.Add(playerInfo);
        }
        return msg;
    }
}