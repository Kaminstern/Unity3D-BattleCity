## 随笔

unity中，Assets/Resources目录是特殊目录，和Resources类型相关联，当使用`Resources.Load<GameObject>(path);`这种语法加载资源时，unity会去Assets/Resources目录下找对应的资源，并加载到内存

Rigidbody刚体是物体的基本物理属性设置，碰撞发生后，带有Rigidbody的物体会产生物理效果；

Collider碰撞器是产生触发物理的条件，如碰撞检测

GameObject和Component是平级关系，不是一条继承路径上的`GameObject.AddComponent`的时候，`Component.gameObject`指向了这个go

`Destroy(component)`：只把这个组件从它挂载的 GameObject 上移除并销毁。GameObject 本身不受影响。
`Destroy(gameObject)`：才销毁整个 GameObject，连同它上面的所有组件和所有子物体。

每个 GameObject 有且仅有一个 `Transform` 组件，它是"必定存在"的特殊组件。`go.transform` 和挂在该物体上任意组件里的 `this.transform` 是 **同一个实例** 。

## 已经改造
