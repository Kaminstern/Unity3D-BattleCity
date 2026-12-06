using Client.Entities;
using Client.Components;
using UnityEngine;
using Client.UI;

namespace Client
{
    public class Test : MonoBehaviour
    {
        void Start()
        {
            // GameObject tankObj = new GameObject("myTank");
            // CtrlTank ctrlTank = tankObj.AddComponent<CtrlTank>();
            // ctrlTank.Init("tankPrefab");
            // // 相机
            // tankObj.AddComponent<CameraFollow>();

            // // 被击打的坦克
            // GameObject tankObj2 = new GameObject("myTank");
            // BaseTank baseTank = tankObj2.AddComponent<BaseTank>();
            // baseTank.Init("tankPrefab");
            // baseTank.transform.position = new Vector3(0, 10, 30);

            PanelManager.Init();
            PanelManager.Open<LoginPanel>();
            PanelManager.Open<TipPanel>("用户名或密码有误！");
        }

        void Update()
        {

        }
    }
}
