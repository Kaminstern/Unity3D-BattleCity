using General.Protos;
using Google.Protobuf;

namespace Server;

public partial class MsgHandler
{
    // 同步位置协议
    public static void MsgSyncTank(ClientState c, IMessage msgBase)
    {
        MsgSyncTank msg = (MsgSyncTank)msgBase;
        Player player = c.player;
        if (player == null)
        {
            return;
        }
        // room
        Room? room = RoomManager.GetRoom(player.roomId);
        if (room == null)
        {
            return;
        }
        // status
        if (room.status != Status.FIGHT)
        {
            return;
        }
        // 是否作弊
        if (Math.Abs(player.x - msg.X) > 5 || Math.Abs(player.y - msg.Y) > 5 || Math.Abs(player.z - msg.Z) > 5)
        {
            Console.WriteLine($"疑似作弊 {player.id}");
        }
        // 更新
        player.x = msg.X;
        player.y = msg.Y;
        player.z = msg.Z;
        player.ex = msg.Ex;
        player.ey = msg.Ey;
        player.ez = msg.Ez;
        // 广播
        msg.Id = player.id;
        room.Broadcast(msg);
    }

    // 开火协议
    public static void MsgFire(ClientState c, IMessage msgBase)
    {
        MsgFire msg = (MsgFire)msgBase;
        Player player = c.player;
        if (player == null)
        {
            return;
        }
        // room
        Room? room = RoomManager.GetRoom(player.roomId);
        if (room == null)
        {
            return;
        }
        // status
        if (room.status != Status.FIGHT)
        {
            return;
        }
        // 广播
        msg.Id = player.id;
        room.Broadcast(msg);
    }

    // 击中协议
    public static void MsgHit(ClientState c, IMessage msgBase)
    {
        MsgHit msg = (MsgHit)msgBase;
        Player player = c.player;
        if (player == null)
        {
            return;
        }
        // targetPlayer
        Player? targetPlayer = PlayerManager.GetPlayer(msg.TargetId);
        if (targetPlayer == null)
        {
            return;
        }
        // room
        Room? room = RoomManager.GetRoom(player.roomId);
        if (room == null)
        {
            return;
        }
        // status
        if (room.status != Status.FIGHT)
        {
            return;
        }
        // 只要有坦克被击中，客户端的Bullet就会发送MsgHit协议，同一次击中，服务端会收到多次协议，需要校验协议的发送者，只处理发射炮弹的玩家的这次发送造成的伤害，不然受击者会受到多段伤害
        if (player.id != msg.Id)
        {
            return;
        }
        // 状态
        int damage = 35;
        targetPlayer.hp -= damage;
        // 广播
        msg.Id = player.id;
        msg.Hp = player.hp;
        msg.Damage = damage;
        room.Broadcast(msg);
    }
}