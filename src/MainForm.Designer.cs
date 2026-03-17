namespace KrixHash;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        panel1 = new Panel();
        labelPath1 = new Label();
        labelHash1 = new Label();
        panel2 = new Panel();
        labelPath2 = new Label();
        labelHash2 = new Label();
        labelResult = new Label();
        buttonClear = new Button();
        labelTitle = new Label();
        panel1.SuspendLayout();
        panel2.SuspendLayout();
        SuspendLayout();
        //
        // labelTitle
        //
        labelTitle = new Label
        {
            AutoSize = true,
            Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold),
            Location = new Point(20, 16),
            Name = "labelTitle",
            Size = new Size(360, 22),
            Text = "KrixHash · SHA256 哈希计算与比对"
        };
        //
        // panel1
        //
        panel1.Controls.Add(labelPath1);
        panel1.Controls.Add(labelHash1);
        panel1.Location = new Point(24, 52);
        panel1.Name = "panel1";
        panel1.Size = new Size(420, 88);
        panel1.TabIndex = 0;
        //
        // labelPath1
        //
        labelPath1.AutoEllipsis = true;
        labelPath1.ForeColor = Color.Gray;
        labelPath1.Location = new Point(12, 12);
        labelPath1.Name = "labelPath1";
        labelPath1.Size = new Size(396, 20);
        labelPath1.Text = "将文件拖放到此处";
        //
        // labelHash1
        //
        labelHash1.Font = new Font("Consolas", 9F);
        labelHash1.Location = new Point(12, 40);
        labelHash1.Name = "labelHash1";
        labelHash1.MaximumSize = new Size(396, 32);
        labelHash1.AutoSize = false;
        labelHash1.Size = new Size(396, 32);
        //
        // panel2
        //
        panel2.Controls.Add(labelPath2);
        panel2.Controls.Add(labelHash2);
        panel2.Location = new Point(24, 152);
        panel2.Name = "panel2";
        panel2.Size = new Size(420, 88);
        panel2.TabIndex = 1;
        //
        // labelPath2
        //
        labelPath2.AutoEllipsis = true;
        labelPath2.ForeColor = Color.Gray;
        labelPath2.Location = new Point(12, 12);
        labelPath2.Name = "labelPath2";
        labelPath2.Size = new Size(396, 20);
        labelPath2.Text = "将文件拖放到此处";
        //
        // labelHash2
        //
        labelHash2.Font = new Font("Consolas", 9F);
        labelHash2.Location = new Point(12, 40);
        labelHash2.Name = "labelHash2";
        labelHash2.MaximumSize = new Size(396, 32);
        labelHash2.AutoSize = false;
        labelHash2.Size = new Size(396, 32);
        //
        // labelResult
        //
        labelResult.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
        labelResult.Location = new Point(24, 256);
        labelResult.Name = "labelResult";
        labelResult.Size = new Size(420, 28);
        labelResult.Text = "请将两个文件分别拖入上方区域";
        labelResult.ForeColor = Color.Gray;
        //
        // buttonClear
        //
        buttonClear.Location = new Point(24, 292);
        buttonClear.Name = "buttonClear";
        buttonClear.Size = new Size(100, 32);
        buttonClear.Text = "清空";
        buttonClear.UseVisualStyleBackColor = true;
        buttonClear.Click += buttonClear_Click;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(464, 341);
        Controls.Add(labelTitle);
        Controls.Add(panel1);
        Controls.Add(panel2);
        Controls.Add(labelResult);
        Controls.Add(buttonClear);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "KrixHash - SHA256 哈希计算器";
        panel1.ResumeLayout(false);
        panel1.PerformLayout();
        panel2.ResumeLayout(false);
        panel2.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private Panel panel1;
    private Label labelPath1;
    private Label labelHash1;
    private Panel panel2;
    private Label labelPath2;
    private Label labelHash2;
    private Label labelResult;
    private Button buttonClear;
    private Label labelTitle;
}
