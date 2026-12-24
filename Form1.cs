using System;
using System.Windows.Forms;

namespace LunchPicker
{
    public partial class Form1 : Form
    {
        // 宣告存放店家名稱的字串陣列
        string[] shops = { "池上飯盒", "pizza hut", "seven", "銅一鍋", "漢堡王", "麥當勞" };

        // 宣告亂數物件
        Random rnd = new Random();

        // 宣告整數變數記錄目前抽到的店家索引
        int index = 0;

        // 宣告布林變數記錄是否已經開始或抽籤
        bool hasDrawn = false;

        // 表單建構子
        public Form1()
        {
            // 初始化表單元件
            InitializeComponent();
        }

        // 表單載入事件
        private void Form1_Load(object sender, EventArgs e)
        {
            // 使用foreach依序讀取陣列裡的店家
            foreach (string shop in shops)
            {
                // 將店家名稱加入ListBox
                lstShops.Items.Add(shop);
            }

            // 設定Label初始文字
            lblResult.Text = "等待抽籤/開始抽獎...";
        }

        // 抽籤按鈕事件
        private void btnDraw_Click(object sender, EventArgs e)
        {
            // 隨機產生店家的索引
            index = rnd.Next(0, shops.Length);

            // 記錄已經抽籤
            hasDrawn = true;

            // 顯示抽中的店家
            lblResult.Text = "今天中午吃 " + shops[index];
        }

        // 開始抽籤按鈕事件
        private void btnStart_Click(object sender, EventArgs e)
        {
            // 記錄已經開始抽籤
            hasDrawn = true;

            // 隨機選擇一家店
            index = rnd.Next(0, shops.Length);

            // 顯示目前選到的店家
            lblResult.Text = shops[index];

            // 啟動計時器
            tmrRoll.Start();
        }

        // 計時器每0.1秒執行一次
        private void tmrRoll_Tick(object sender, EventArgs e)
        {
            // 隨機產生一個店家的索引
            index = rnd.Next(0, shops.Length);

            // 將隨機選到的店家顯示在Label
            lblResult.Text = shops[index];
        }

        // 停止抽籤按鈕事件
        private void btnStop_Click(object sender, EventArgs e)
        {
            // 判斷是否已經開始或抽籤
            if (hasDrawn == false)
            {
                // 顯示提醒訊息
                lblResult.Text = "請先按開始或抽籤";
            }
            else
            {
                // 停止計時器
                tmrRoll.Stop();

                // 顯示最後抽中的店家
                lblResult.Text = "今天中午吃 " + shops[index];
            }
        }

        // 下一次按鈕事件
        private void Button1_Click(object sender, EventArgs e)
        {
            // 停止計時器
            tmrRoll.Stop();

            // 清空ListBox
            lstShops.Items.Clear();

            // 使用foreach重新加入所有店家
            foreach (string shop in shops)
            {
                // 將店家名稱加入ListBox
                lstShops.Items.Add(shop);
            }

            // 將Label恢復初始文字
            lblResult.Text = "等待抽籤/開始抽獎...";

            // 將索引恢復成0
            index = 0;

            // 將抽籤狀態恢復成尚未開始
            hasDrawn = false;
        }
    }
}