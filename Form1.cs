using System; // 使用 Random 與 EventArgs 等類型
using System.Windows.Forms; // 使用 Windows Forms 控制項

namespace LunchPicker
{
    public partial class Form1 : Form
    {
        // 功能 1：宣告店家陣列及亂數產生器
        string[] shops = { "family", "711", "火鍋店a", "摩斯漢堡", "三商巧福", "早到晚到" };
        Random rnd = new Random(); // 建立亂數產生器

        // 功能 3：記錄已完成的抽籤次數
        int drawCount = 0;

        public Form1()
        {
            InitializeComponent(); // 建立表單上的控制項

            // 將控制項的事件連接到對應的程式碼
            this.Load += Form1_Load;
            btnDraw.Click += btnDraw_Click;
            btnStart.Click += btnStart_Click;
            btnStop.Click += btnStop_Click;
            btnAdd.Click += btnAdd_Click; // 綁定新增店家的 Click 事件
            tmrRoll.Tick += tmrRoll_Tick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 功能 1：逐一將陣列內的店名加入清單
            foreach (string shop in shops)
            {
                lstShops.Items.Add(shop); // 將目前的店名加入 ListBox
            }
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            if (!tmrRoll.Enabled) // 只有店名沒有跳動時才直接抽籤
            {
                int index = rnd.Next(0, shops.Length); // 隨機取得有效索引
                lblResult.Text = shops[index]; // 顯示抽中的店家

                drawCount = drawCount + 1; // 完成一次抽籤，次數加 1
                lblCount.Text = "抽籤次數：" + drawCount + " 次"; // 更新次數
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (!tmrRoll.Enabled) // 尚未開始跳動時才啟動
            {
                int index = rnd.Next(0, shops.Length); // 先抽出一家店
                lblResult.Text = shops[index]; // 立即顯示店名
                tmrRoll.Start(); // 啟動 Timer，開始快速顯示店名
            }
        }

        private void tmrRoll_Tick(object sender, EventArgs e)
        {
            int index = rnd.Next(0, shops.Length); // 每 0.1 秒抽一個索引
            lblResult.Text = shops[index]; // 更新店名，不增加抽籤次數
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (tmrRoll.Enabled) // 只有正在跳動時才結束抽籤
            {
                tmrRoll.Stop(); // 停止 Timer，保留目前顯示的店家
                drawCount = drawCount + 1; // 完成一次抽籤，次數加 1
                lblCount.Text = "抽籤次數：" + drawCount + " 次"; // 更新次數
            }
        }

        // 功能 4：新增店家
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (tmrRoll.Enabled) // 跳動中不可新增
            {
                MessageBox.Show("請先按停，再新增店家。");
            }
            else
            {
                string newShop = txtShop.Text.Trim(); // 去除前後空白
                bool exists = false; // 記錄店名是否重複

                foreach (string shop in shops) // 逐一檢查現有店家
                {
                    if (string.Equals(shop, newShop, StringComparison.OrdinalIgnoreCase))
                    {
                        exists = true; // 找到相同店名
                    }
                }

                if (newShop == "") // 不接受空白名稱
                {
                    MessageBox.Show("請輸入店家名稱。");
                }
                else if (exists) // 不接受重複店名
                {
                    MessageBox.Show("這家店已經在清單中。");
                }
                else
                {
                    Array.Resize(ref shops, shops.Length + 1); // 陣列增加一格
                    shops[shops.Length - 1] = newShop; // 將新店家存進最後一格
                    lstShops.Items.Add(newShop); // 同時顯示在 ListBox
                    txtShop.Clear(); // 清空輸入框
                }
            }
        }
    }
}
