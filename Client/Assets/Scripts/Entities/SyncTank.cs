using Client.Components;
using General.Protos;
using UnityEngine;

namespace Client.Entities
{
    public class SyncTank : BaseTank
    {
        private Vector3 lastPos;
        private Vector3 lastRot;
        private Vector3 forecastPos;
        private Vector3 forecastRot;
        private float forecastTime;

        public new void Update()
        {
            base.Update();
            ForecastUpdate();
        }

        // 更新位置
        public void ForecastUpdate()
        {
            // 时间
            float t = (Time.time - forecastTime) / CtrlTank.syncInterval;
            t = Mathf.Clamp(t, 0f, 1f);
            // 位置
            Vector3 pos = transform.position;
            pos = Vector3.Lerp(pos, forecastPos, t);
            transform.position = pos;
            // 旋转
            Quaternion quat = transform.rotation;
            Quaternion forecastQuat = Quaternion.Euler(forecastRot);
            quat = Quaternion.Lerp(quat, forecastQuat, t);
            transform.rotation = quat;
        }

        // 重写Init，使得同步坦克完全由网络信息驱动，不受物理系统影响
        public override void Init(string skinPath)
        {
            base.Init(skinPath);
            // 不受物理运功影响
            rigidbody.constraints = RigidbodyConstraints.FreezeAll;
            rigidbody.useGravity = false;
            // 初始化预测信息
            lastPos = transform.position;
            lastRot = transform.eulerAngles;
            forecastPos = transform.position;
            forecastRot = transform.eulerAngles;
            forecastTime = Time.time;
        }

        // 移动同步
        public void SyncPos(MsgSyncTank msg)
        {
            // 预测位置
            Vector3 pos = new Vector3(msg.X, msg.Y, msg.Z);
            Vector3 rot = new Vector3(msg.Ex, msg.Ey, msg.Ez);
            forecastPos = pos + 2 * (pos - lastPos);
            forecastRot = rot + 2 * (rot - lastRot);
            // 更新
            lastPos = pos;
            lastRot = rot;
            forecastTime = Time.time;
            // 炮塔（没有预测，直接赋值）
            Vector3 le = turret.localEulerAngles;
            le.y = msg.TurretY;
            turret.localEulerAngles = le;
        }

        // 开火同步
        public void SyncFire(MsgFire msg)
        {
            Bullet bullet = Fire();
            // 更新坐标
            Vector3 pos = new Vector3(msg.X, msg.Y, msg.Z);
            Vector3 rot = new Vector3(msg.Ex, msg.Ey, msg.Ez);
            bullet.transform.position = pos;
            bullet.transform.eulerAngles = rot;
        }
    }
}