using System.Collections;
using System.Collections.Generic;
using Client.Components;
using UnityEngine;

namespace Client.Entities
{
    public class BaseTank : MonoBehaviour
    {
        // 坦克模型
        private GameObject skin;
        // 转向速度
        public float steer = 20;
        // 移动速度
        public float speed = 30f;

        // 炮台旋转速度
        public float turretSpeed = 30f;
        // 炮塔
        public Transform turret;
        // 炮管
        public Transform gun;
        // 发射炮
        public Transform firePoint;

        // 物理
        protected Rigidbody rigidbody;

        // 炮弹CD时间
        public float fireCd = 0.5f;
        // 上次发射炮弹的时间
        public float lastFireTime = 0;

        public float hp = 100;

        // 坦克所属玩家
        public string id = "";
        // 坦克所属阵营
        public int camp = 0;

        public void Start()
        {

        }

        public void Update()
        {

        }

        public virtual void Init(string skinPath)
        {
            // 皮肤
            GameObject skinRes = ResManager.LoadPrefab(skinPath);
            skin = (GameObject)Instantiate(skinRes);
            skin.transform.parent = this.transform;
            skin.transform.localPosition = Vector3.zero;
            skin.transform.localEulerAngles = Vector3.zero;

            // 物理
            rigidbody = gameObject.AddComponent<Rigidbody>();
            BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
            boxCollider.center = new Vector3(0, 2.5f, 1.47f);
            boxCollider.size = new Vector3(7, 5, 12);

            // 炮塔炮管
            turret = skin.transform.Find("Turret");
            gun = turret.transform.Find("Gun");
            firePoint = gun.transform.Find("FirePoint");
        }

        // 发射炮弹
        public Bullet Fire()
        {
            // 已经死亡
            if (IsDie())
            {
                return null;
            }

            // 产生炮弹
            GameObject bulletObj = new GameObject("bullet");
            Bullet bullet = bulletObj.AddComponent<Bullet>();
            bullet.Init();
            bullet.tank = this;

            // 位置
            bullet.transform.position = firePoint.position;
            bullet.transform.rotation = firePoint.rotation;

            // 更新时间
            lastFireTime = Time.time;
            return bullet;
        }

        // 被攻击
        public void Attacked(float att)
        {
            if (IsDie())
            {
                return;
            }

            hp -= att;
            if (IsDie())
            {
                // 显示焚烧效果
                GameObject obj = ResManager.LoadPrefab("explosion");
                GameObject explosion = Instantiate(obj, transform.position, transform.rotation);
                explosion.transform.SetParent(transform);
            }
        }

        public bool IsDie()
        {
            return hp <= 0;
        }
    }
}