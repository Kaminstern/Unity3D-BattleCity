using Google.Protobuf;

namespace Server;

public class Player
{
    // id
    public string id = "";
    // 指向ClientState
    public ClientState state;
    // 坐标和选装
    public float x;
    public float y;
    public float z;
    public float ex;
    public float ey;
    public float ez;

    // 在哪个房间
    public int roomId = -1;
    // 阵营
    public int camp = 1;
    // 坦克生命值
    public int hp = 100;

    // 数据库数据
    public PlayerData data;

    public Player(ClientState state)
    {
        this.state = state;
    }

    // 发送信息（找到player关联的客户端，然后给这个关联的客户端发送协议）
    public void Send(IMessage msgBase)
    {
        NetManager.Send(state, msgBase);
    }
}