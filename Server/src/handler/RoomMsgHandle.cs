using General.Protos;
using Google.Protobuf;

namespace Server;

public partial class MsgHandler
{
    // 查询战绩
    public static void MsgGetAchieve(ClientState c, IMessage msgBase)
    {
        MsgGetAchieve msg = (MsgGetAchieve)msgBase;
        Player player = c.player;
        if (player == null)
        {
            return;
        }

        msg.Win = player.data.Win;
        msg.Lost = player.data.Lost;

        player.Send(msg);
    }

    // 请求房间列表
    public static void MsgGetRoomList(ClientState c, IMessage msgBase)
    {
        MsgGetRoomList msg = (MsgGetRoomList)msgBase;
        Player player = c.player;
        if (player == null)
        {
            return;
        }

        player.Send(RoomManager.ToMsg());
    }

    // 创建房间
    public static void MsgCreateRoom(ClientState c, IMessage msgBase)
    {
        MsgCreateRoom msg = (MsgCreateRoom)msgBase;
        Player player = c.player;
        if (player == null)
        {
            return;
        }
        // 已经在房间里了
        if (player.roomId >= 0)
        {
            msg.Result = 1;
            player.Send(msg);
            return;
        }
        // 创建
        Room room = RoomManager.AddRoom();
        room.AddPlayer(player.id);
        msg.Result = 0;
        player.Send(msg);
    }

    // 进入房间
    public static void MsgEnterRoom(ClientState c, IMessage msgBase)
    {
        MsgEnterRoom msg = (MsgEnterRoom)msgBase;
        Player player = c.player;
        if (player == null)
        {
            return;
        }
        // 已经在房间里了
        if (player.roomId >= 0)
        {
            msg.Result = 1;
            player.Send(msg);
            return;
        }
        // 获取房间
        Room? room = RoomManager.GetRoom(msg.Id);
        if (room == null)
        {
            msg.Result = 1;
            player.Send(msg);
            return;
        }
        // 进入
        if (!room.AddPlayer(player.id))
        {
            msg.Result = 1;
            player.Send(msg);
            return;
        }
        // 返回成功进入协议
        msg.Result = 0;
        player.Send(msg);
    }

    // 获取房间信息
    public static void MsgGetRoomInfo(ClientState c, IMessage msgBase)
    {
        MsgGetRoomInfo msg = (MsgGetRoomInfo)msgBase;
        Player player = c.player;
        if (player == null)
        {
            return;
        }
        Room? room = RoomManager.GetRoom(player.roomId);
        if (room == null)
        {
            player.Send(msg);
            return;
        }
        player.Send(room.ToMsg());
    }

    // 离开房间
    public static void MsgLeaveRoom(ClientState c, IMessage msgBase)
    {
        MsgLeaveRoom msg = (MsgLeaveRoom)msgBase;
        Player player = c.player;
        if (player == null)
        {
            return;
        }
        Room? room = RoomManager.GetRoom(player.roomId);
        if (room == null)
        {
            msg.Result = 1;
            player.Send(msg);
            return;
        }
        room.RemovePlayer(player.id);
        // 返回正确离开房间协议
        msg.Result = 0;
        player.Send(msg);
    }

    // 请求开始战斗
    public static void MsgStartBattle(ClientState c, IMessage msgBase)
    {
        MsgStartBattle msg = (MsgStartBattle)msgBase;
        Player player = c.player;
        if (player == null)
        {
            return;
        }
        Room? room = RoomManager.GetRoom(player.roomId);
        if (room == null)
        {
            msg.Result = 1;
            player.Send(msg);
            return;
        }
        // 是否是房主
        if (!room.isOwner(player))
        {
            msg.Result = 1;
            player.Send(msg);
            return;
        }
        // 开战
        if (!room.StartBattle())
        {
            msg.Result = 1;
            player.Send(msg);
            return;
        }
        // 成功
        msg.Result = 0;
        player.Send(msg);
    }
}