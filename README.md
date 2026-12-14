## 随笔

unity中，Assets/Resources目录是特殊目录，和Resources类型相关联，当使用`Resources.Load<GameObject>(path);`这种语法加载资源时，unity会去Assets/Resources目录下找对应的资源，并加载到内存

Rigidbody刚体是物体的基本物理属性设置，碰撞发生后，带有Rigidbody的物体会产生物理效果；

Collider碰撞器是产生触发物理的条件，如碰撞检测

GameObject和Component是平级关系，不是一条继承路径上的`GameObject.AddComponent`的时候，`Component.gameObject`指向了这个go

`Destroy(component)`：只把这个组件从它挂载的 GameObject 上移除并销毁。GameObject 本身不受影响。
`Destroy(gameObject)`：才销毁整个 GameObject，连同它上面的所有组件和所有子物体。

每个 GameObject 有且仅有一个 `Transform` 组件，它是"必定存在"的特殊组件。`go.transform` 和挂在该物体上任意组件里的 `this.transform` 是 **同一个实例** 。

用 `new` 是为了在派生类中定义一个与基类同名的 **新方法** ，隐藏基类方法，从而在 Unity 这种按方法名反射调用的场景下“替代”基类的 `Update` 行为，并且可以通过 `base.Update()` 手动调用基类实现。
但它 **不是重写** ，不参与虚方法分派，也不改变通过基类引用调用时的行为

Vector3.Lerp计算两个向量之间线性插值的方法，三个参数表示初始位置from、目标位置to和参数t，公式为from+(to-from)*t为Lerp的返回值。Quaternion.Lerp是计算两个旋转角度之间线性插值的方法

使用的状态同步，每隔一个时间间隔，上报自己的状态到服务端

## 已经改造
