using UnityEngine;
using UnityEngine.UI;

namespace Client.UI
{
    public class ResultPanel : BasePanel
    {
        // 胜利提示图片
        private Image winImage;
        // 失败提示图片
        private Image lostImage;
        // 确定按钮
        private Button okBtn;

        public override void OnInit()
        {
            skinPath = "ResultPanel";
            layer = PanelManager.Layer.Tip;
        }

        public override void OnShow(params object[] args)
        {
            winImage = skin.transform.Find("WinImage").GetComponent<Image>();
            lostImage = skin.transform.Find("LostImage").GetComponent<Image>();
            okBtn = skin.transform.Find("OkBtn").GetComponent<Button>();

            // 监听
            okBtn.onClick.AddListener(OnOkClick);

            // 显示图片
            if (args.Length == 1)
            {
                bool isWin = (bool)args[0];
                if (isWin)
                {
                    winImage.gameObject.SetActive(true);
                    lostImage.gameObject.SetActive(false);
                }
                else
                {
                    winImage.gameObject.SetActive(false);
                    lostImage.gameObject.SetActive(true);
                }
            }
        }

        public override void OnClose()
        {

        }

        // 按下确定按钮
        public void OnOkClick()
        {
            PanelManager.Open<RoomPanel>();
            Close();
        }
    }
}