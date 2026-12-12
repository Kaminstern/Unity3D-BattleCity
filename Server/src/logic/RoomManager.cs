using General.Protos;
using Google.Protobuf;

namespace Server;
    public class RoomManager
    {
        // 最大id，每创建一个房间，maxId+1
        private static int maxId = 1;
        // 房间列表
        public static Dictionary<int, Room> rooms = new Dictionary<int, Room>();

        // 获取房间
        public static Room? GetRoom(int id)
        {
            if (rooms.ContainsKey(id))
            {
                return rooms[id];
            }
            return null;
        }

        // 添加房间
        public static Room AddRoom()
        {
            Room room = new Room
            {
                id = maxId++,
            };
            rooms.Add(room.id, room);
            return room;
        }

        //  删除房间
        public static bool RemoveRoom(int id)
        {
            rooms.Remove(id);
            return true;
        }

        // 根据当前房间信息，生成MsgGetRoomList对象
        public static IMessage ToMsg()
        {
            MsgGetRoomList msg = new MsgGetRoomList();
            foreach (Room room in rooms.Values)
            {
                RoomInfo roomInfo = new RoomInfo
                {
                    Id = room.id,
                    Count = room.playerIds.Count,
                    Status = (int)room.status
                };
                msg.Rooms.Add(roomInfo);
            }
            return msg;
        }
    }