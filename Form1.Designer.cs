namespace LunchPicker
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnDraw = new Button();
            lstShops = new ListBox();
            btnStart = new Button();
            btnStop = new Button();
            lblResult = new Label();
            tmrRoll = new System.Windows.Forms.Timer(components);
            button1 = new Button();
            SuspendLayout();
            // 
            // btnDraw
            // 
            btnDraw.Location = new Point(320, 14);
            btnDraw.Margin = new Padding(5);
            btnDraw.Name = "btnDraw";
            btnDraw.Size = new Size(118, 37);
            btnDraw.TabIndex = 0;
            btnDraw.Text = "抽籤";
            btnDraw.UseVisualStyleBackColor = true;
            btnDraw.Click += btnDraw_Click;
            // 
            // lstShops
            // 
            lstShops.FormattingEnabled = true;
            lstShops.Location = new Point(14, 14);
            lstShops.Margin = new Padding(5);
            lstShops.Name = "lstShops";
            lstShops.Size = new Size(176, 148);
            lstShops.TabIndex = 1;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(200, 14);
            btnStart.Margin = new Padding(5);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(118, 37);
            btnStart.TabIndex = 0;
            btnStart.Text = "開始";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(200, 61);
            btnStop.Margin = new Padding(5);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(118, 37);
            btnStop.TabIndex = 0;
            btnStop.Text = "停";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Microsoft JhengHei UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 136);
            lblResult.Location = new Point(200, 136);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(96, 26);
            lblResult.TabIndex = 2;
            lblResult.Text = "今天吃？";
            // 
            // tmrRoll
            // 
            tmrRoll.Tick += tmrRoll_Tick;
            // 
            // button1
            // 
            button1.Location = new Point(320, 61);
            button1.Margin = new Padding(5);
            button1.Name = "button1";
            button1.Size = new Size(118, 37);
            button1.TabIndex = 0;
            button1.Text = "下一次";
            button1.UseVisualStyleBackColor = true;
            button1.Click += Button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(452, 282);
            Controls.Add(lblResult);
            Controls.Add(button1);
            Controls.Add(lstShops);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(btnDraw);
            Font = new Font("Microsoft JhengHei UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 136);
            Margin = new Padding(5);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDraw;
        private ListBox lstShops;
        private Button btnStart;
        private Button btnStop;
        private Label lblResult;
        private System.Windows.Forms.Timer tmrRoll;
        private Button button1;
    }
}
