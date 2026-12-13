using System.Collections;
using System.Collections.Generic;
using Client.Components;
using General.Protos;
using UnityEngine;

namespace Client.Entities
{
    public class CtrlTank : BaseTank
    {
        // 上一次发送同步信息的时间
        private float lastSendSyncTime = 0;
        // 同步帧率
        public static float syncInterval = 0.1f;

        public new void Update()
        {
            base.Update();
            // 移动控制
            MoveUpdate();

            // 炮塔控制
            TurretUpdate();

            // 开炮
            FireUpdate();

            // 发送同步信息
            SyncUpdate();
        }

        // 移动控制
        public void MoveUpdate()
        {
            if (IsDie())
            {
                return;
            }

            // 旋转
            float x = Input.GetAxis("Horizontal");
            transform.Rotate(0, x * steer * Time.deltaTime, 0);

            // 前进后退
            float y = Input.GetAxis("Vertical");
            Vector3 s = y * transform.forward * speed * Time.deltaTime;
            transform.position += s;
        }

        public void TurretUpdate()
        {
            if (IsDie())
            {
                return;
            }

            // 获得轴向
            float axis = 0;
            if (Input.GetKey(KeyCode.Q))
            {
                axis = -1;
            }
            else if (Input.GetKey(KeyCode.E))
            {
                axis = 1;
            }

            // 旋转角度
            Vector3 le = turret.localEulerAngles;
            le.y += axis * Time.deltaTime * turretSpeed;
            turret.localEulerAngles = le;
        }

        public void FireUpdate()
        {
            if (IsDie())
            {
                return;
            }

            if (!Input.GetKey(KeyCode.Space))
            {
                return;
            }
            if (Time.time - lastFireTime < fireCd)
            {
                return;
            }
            Bullet bullet = Fire();
            // 发送同步协议
            MsgFire msg = new MsgFire
            {
                X = bullet.transform.position.x,
                Y = bullet.transform.position.y,
                Z = bullet.transform.position.z,
                Ex = bullet.transform.eulerAngles.x,
                Ey = bullet.transform.eulerAngles.y,
                Ez = bullet.transform.eulerAngles.z,
            };
            NetManager.Send(msg);
        }

        public void SyncUpdate()
        {
            // 判断时间间隔
            if (Time.time - lastSendSyncTime < syncInterval)
            {
                return;
            }
            lastSendSyncTime = Time.time;
            // 发送同步协议
            MsgSyncTank msg = new MsgSyncTank
            {
                X = transform.position.x,
                Y = transform.position.y,
                Z = transform.position.z,
                Ex = transform.eulerAngles.x,
                Ey = transform.eulerAngles.y,
                Ez = transform.eulerAngles.z,
                TurretY = turret.localEulerAngles.y,
            };
            NetManager.Send(msg);
        }
    }
}