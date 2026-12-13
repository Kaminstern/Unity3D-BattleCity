namespace Server;
public partial class EventHandler
{
    public static void OnDisconnect(ClientState cs)
    {
        Console.WriteLine("Close");
        // 玩家退出游戏下线
        // player下线
        if (cs.player != null)
        {
            // 离开战场
            int roomId = cs.player.roomId;
            if(roomId >= 0)
            {
                Room room = RoomManager.GetRoom(roomId)!;
                room.RemovePlayer(cs.player.id);
            }
            Console.WriteLine($"保存: id={cs.player.id},data={cs.player.data.Text}");
            // 保存
            DbManager.UpdatePlayerData(cs.player.id, cs.player.data);
            // 移除
            PlayerManager.RemovePlayer(cs.player.id);
        }
    }

    public static void OnTimer()
    {
        CheckPing();
        RoomManager.Update();
    }

    private static void CheckPing()
    {
        long now = Environment.TickCount64;
        foreach(ClientState cs in NetManager.clients.Values)
        {
            if(now - cs.lastPingTime > NetManager.pingInterval * 1000)
            {
                Console.WriteLine($"心跳超时：{cs.socket.RemoteEndPoint}");
                NetManager.Close(cs);
            }
        }
    }
}