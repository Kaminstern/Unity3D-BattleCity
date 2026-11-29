using UnityEngine;

namespace Client
{
    // 基于Resources.Load的资源管理器
    public class ResManager : MonoBehaviour
    {
        // 加载预设
        public static GameObject LoadPrefab(string path)
        {
            return Resources.Load<GameObject>(path);
        }
    }
}