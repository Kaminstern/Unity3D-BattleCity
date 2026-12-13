using System.Collections;
using System.Collections.Generic;
using Client.Entities;
using General.Protos;
using UnityEngine;

namespace Client.Components
{
    public class Bullet : MonoBehaviour
    {
        // 移动速度
        public float speed = 100f;
        // 发射者
        public BaseTank tank;
        // 炮弹模型
        public GameObject skin;
        // 物理
        Rigidbody rigidbody;

        public void Init()
        {
            // 皮肤
            GameObject skinRes = ResManager.LoadPrefab("bulletPrefab");
            skin = (GameObject)Instantiate(skinRes);
            skin.transform.parent = this.transform;
            skin.transform.localEulerAngles = Vector3.zero;
            skin.transform.localPosition = Vector3.zero;

            // 物理
            rigidbody = gameObject.AddComponent<Rigidbody>();
            rigidbody.useGravity = false;
        }

        public void Update()
        {
            // 向前移动
            transform.position += transform.forward * speed * Time.deltaTime;
        }

        public void OnCollisionEnter(Collision collision)
        {
            // 打到坦克
            GameObject collObj = collision.gameObject;
            BaseTank hitTank = collObj.GetComponent<BaseTank>();
            // 不打自己
            if (hitTank == tank)
            {
                return;
            }
            // 打到其它坦克
            if (hitTank != null)
            {
                SendMsgHit(tank, hitTank);
            }
            // 显示爆炸效果
            GameObject explode = ResManager.LoadPrefab("fire");
            GameObject fx = Instantiate(explode, transform.position, transform.rotation);
            Destroy(fx, 1f); // 1 秒后销毁这个特效
            // 摧毁自身
            Destroy(gameObject);
        }

        // 将扣血、摧毁，以服务端的信息为准
        public void SendMsgHit(BaseTank tank, BaseTank hitTank)
        {
            if (tank == null || hitTank == null)
            {
                return;
            }
            // 不是自己发出的炮弹
            if (tank.id != GameMain.id)
            {
                return;
            }
            MsgHit msg = new MsgHit
            {
                TargetId = hitTank.id,
                Id = tank.id,
                X = transform.position.x,
                Y = transform.position.y,
                Z = transform.position.z,
            };
            NetManager.Send(msg);
        }
    }
}
