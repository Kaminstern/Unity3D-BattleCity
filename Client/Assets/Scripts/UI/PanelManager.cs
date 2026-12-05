using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Client.UI
{
    public static class PanelManager
    {
        public enum Layer
        {
            Panel,
            Tip,
        }
        // 层级列表
        public static Dictionary<Layer, Transform> layers = new Dictionary<Layer, Transform>();

        // 面板列表
        public static Dictionary<string, BasePanel> panels = new Dictionary<string, BasePanel>();

        // 结构
        public static Transform root;
        public static Transform canvas;

        // 初始化
        public static void Init()
        {
            root = GameObject.Find("Root").transform;
            canvas = root.Find("Canvas").transform;
            Transform panel = canvas.Find("Panel");
            Transform tip = canvas.Find("Tip");
            layers.Add(PanelManager.Layer.Panel, panel);
            layers.Add(PanelManager.Layer.Tip, tip);
        }

        // 打开面板
        public static void Open<T>(params Object[] para) where T : BasePanel
        {
            
        }

        // 关闭面板
        public static void Close(string name)
        {
            
        }

    }
}