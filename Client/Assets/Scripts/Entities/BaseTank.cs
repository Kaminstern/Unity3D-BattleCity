using System.Collections;
using System.Collections.Generic;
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
        public float speed = 3f;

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
            gun = skin.transform.Find("Gun");
            firePoint = skin.transform.Find("FirePoint");
        }
    }
}