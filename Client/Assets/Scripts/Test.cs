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
        }

        void Update()
        {

        }
    }
}
