namespace LunchPicker
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTitle = new Label();
            lblShopTitle = new Label();
            lstShops = new ListBox();
            lblResult = new Label();
            lblCount = new Label();
            btnDraw = new Button();
            btnStart = new Button();
            btnStop = new Button();
            tmrRoll = new System.Windows.Forms.Timer(components);
            lblAddShop = new Label();
            txtShop = new TextBox();
            btnAdd = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft JhengHei UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(35, 47, 43);
            lblTitle.Location = new Point(28, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(204, 35);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "午餐吃什麼抽籤";
            // 
            // lblShopTitle
            // 
            lblShopTitle.AutoSize = true;
            lblShopTitle.Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold);
            lblShopTitle.ForeColor = Color.FromArgb(35, 47, 43);
            lblShopTitle.Location = new Point(32, 91);
            lblShopTitle.Name = "lblShopTitle";
            lblShopTitle.Size = new Size(69, 19);
            lblShopTitle.TabIndex = 1;
            lblShopTitle.Text = "店家清單";
            // 
            // lstShops
            // 
            lstShops.BackColor = Color.White;
            lstShops.Font = new Font("Microsoft JhengHei UI", 12F);
            lstShops.ForeColor = Color.FromArgb(35, 47, 43);
            lstShops.FormattingEnabled = true;
            lstShops.IntegralHeight = false;
            lstShops.Location = new Point(32, 120);
            lstShops.Name = "lstShops";
            lstShops.Size = new Size(220, 169);
            lstShops.TabIndex = 2;
            // 
            // lblResult
            // 
            lblResult.BackColor = Color.FromArgb(223, 238, 226);
            lblResult.Font = new Font("Microsoft JhengHei UI", 26F, FontStyle.Bold);
            lblResult.ForeColor = Color.FromArgb(35, 85, 56);
            lblResult.Location = new Point(276, 91);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(412, 140);
            lblResult.TabIndex = 3;
            lblResult.Text = "今天吃？";
            lblResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCount
            // 
            lblCount.Font = new Font("Microsoft JhengHei UI", 11F);
            lblCount.ForeColor = Color.FromArgb(65, 80, 71);
            lblCount.Location = new Point(276, 244);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(412, 30);
            lblCount.TabIndex = 4;
            lblCount.Text = "抽籤次數：0 次";
            lblCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnDraw
            // 
            btnDraw.BackColor = Color.FromArgb(35, 100, 65);
            btnDraw.FlatAppearance.BorderSize = 0;
            btnDraw.FlatStyle = FlatStyle.Flat;
            btnDraw.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold);
            btnDraw.ForeColor = Color.White;
            btnDraw.Location = new Point(276, 292);
            btnDraw.Name = "btnDraw";
            btnDraw.Size = new Size(132, 66);
            btnDraw.TabIndex = 5;
            btnDraw.Text = "抽籤";
            btnDraw.UseVisualStyleBackColor = false;
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.FromArgb(224, 238, 226);
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold);
            btnStart.ForeColor = Color.FromArgb(35, 85, 56);
            btnStart.Location = new Point(416, 292);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(132, 66);
            btnStart.TabIndex = 6;
            btnStart.Text = "開始";
            btnStart.UseVisualStyleBackColor = false;
            // 
            // btnStop
            // 
            btnStop.BackColor = Color.FromArgb(249, 230, 219);
            btnStop.FlatAppearance.BorderSize = 0;
            btnStop.FlatStyle = FlatStyle.Flat;
            btnStop.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold);
            btnStop.ForeColor = Color.FromArgb(130, 55, 33);
            btnStop.Location = new Point(556, 292);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(132, 66);
            btnStop.TabIndex = 7;
            btnStop.Text = "停";
            btnStop.UseVisualStyleBackColor = false;
            // 
            // lblAddShop
            // 
            lblAddShop.AutoSize = true;
            lblAddShop.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lblAddShop.ForeColor = Color.FromArgb(35, 47, 43);
            lblAddShop.Location = new Point(32, 296);
            lblAddShop.Name = "lblAddShop";
            lblAddShop.Size = new Size(64, 18);
            lblAddShop.TabIndex = 8;
            lblAddShop.Text = "新增店家";
            // 
            // txtShop
            // 
            txtShop.Font = new Font("Microsoft JhengHei UI", 11F);
            txtShop.Location = new Point(32, 325);
            txtShop.MaxLength = 24;
            txtShop.Name = "txtShop";
            txtShop.Size = new Size(148, 26);
            txtShop.TabIndex = 9;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(35, 100, 65);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(188, 324);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(64, 32);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "新增";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 248, 244);
            ClientSize = new Size(720, 390);
            Controls.Add(lblTitle);
            Controls.Add(lblShopTitle);
            Controls.Add(lstShops);
            Controls.Add(lblResult);
            Controls.Add(lblCount);
            Controls.Add(btnDraw);
            Controls.Add(btnStart);
            Controls.Add(btnStop);
            Controls.Add(lblAddShop);
            Controls.Add(txtShop);
            Controls.Add(btnAdd);
            Font = new Font("Microsoft JhengHei UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "43050234 謝昱謙";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblShopTitle;
        private System.Windows.Forms.ListBox lstShops;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Button btnDraw;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Timer tmrRoll;
        private System.Windows.Forms.Label lblAddShop;
        private System.Windows.Forms.TextBox txtShop;
        private System.Windows.Forms.Button btnAdd;
    }
}
