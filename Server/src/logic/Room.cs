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