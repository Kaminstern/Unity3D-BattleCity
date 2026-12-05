using Client.Entities;
using Client.Components;
using UnityEngine;

namespace Client
{
    public class Test : MonoBehaviour
    {
        void Start()
        {
            GameObject tankObj = new GameObject("myTank");
            CtrlTank ctrlTank = tankObj.AddComponent<CtrlTank>();
            ctrlTank.Init("tankPrefab");
            // 相机
            tankObj.AddComponent<CameraFollow>();

            // 被击打的坦克
            GameObject tankObj2 = new GameObject("myTank");
            BaseTank baseTank = tankObj2.AddComponent<BaseTank>();
            baseTank.Init("tankPrefab");
            baseTank.transform.position = new Vector3(0, 10, 30);
        }

        void Update()
        {

        }
    }
}
