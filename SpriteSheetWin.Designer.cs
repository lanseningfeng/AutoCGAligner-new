namespace AutoCGAligner
{
    partial class SpriteSheetWin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.splitGroup = new System.Windows.Forms.GroupBox();
            this.cutCountLabel = new System.Windows.Forms.Label();
            this.detectButton = new System.Windows.Forms.Button();
            this.minWidthLabel = new System.Windows.Forms.Label();
            this.minWidthValue = new System.Windows.Forms.NumericUpDown();
            this.edgeThreshLabel = new System.Windows.Forms.Label();
            this.edgeThreshValue = new System.Windows.Forms.NumericUpDown();
            this.edgeSideLabel = new System.Windows.Forms.Label();
            this.edgeBothRadio = new System.Windows.Forms.RadioButton();
            this.edgeFirstRadio = new System.Windows.Forms.RadioButton();
            this.edgeLastRadio = new System.Windows.Forms.RadioButton();
            this.bgGroup = new System.Windows.Forms.GroupBox();
            this.noBgRadio = new System.Windows.Forms.RadioButton();
            this.maskModeRadio = new System.Windows.Forms.RadioButton();
            this.colorModeRadio = new System.Windows.Forms.RadioButton();
            this.maskPanel = new System.Windows.Forms.Panel();
            this.alphaThreshLabel = new System.Windows.Forms.Label();
            this.alphaThreshValue = new System.Windows.Forms.NumericUpDown();
            this.featherLabel = new System.Windows.Forms.Label();
            this.featherValue = new System.Windows.Forms.NumericUpDown();
            this.alphaThreshTip = new System.Windows.Forms.Label();
            this.colorPanel = new System.Windows.Forms.Panel();
            this.colorDegreeLabel = new System.Windows.Forms.Label();
            this.colorDegreeValue = new System.Windows.Forms.NumericUpDown();
            this.previewGroup = new System.Windows.Forms.GroupBox();
            this.previewPanel = new System.Windows.Forms.Panel();
            this.sheetPreview = new System.Windows.Forms.PictureBox();
            this.confirmButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();

            this.splitGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.minWidthValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.edgeThreshValue)).BeginInit();
            this.bgGroup.SuspendLayout();
            this.maskPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.alphaThreshValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.featherValue)).BeginInit();
            this.colorPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.colorDegreeValue)).BeginInit();
            this.previewGroup.SuspendLayout();
            this.previewPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sheetPreview)).BeginInit();
            this.SuspendLayout();

            // ── splitGroup ──
            this.splitGroup.Location = new System.Drawing.Point(12, 12);
            this.splitGroup.Size = new System.Drawing.Size(480, 155);
            this.splitGroup.Text = "边缘分割";
            this.splitGroup.Controls.AddRange(new System.Windows.Forms.Control[] {
                edgeSideLabel, edgeBothRadio, edgeFirstRadio, edgeLastRadio,
                edgeThreshLabel, edgeThreshValue, minWidthLabel, minWidthValue,
                detectButton, cutCountLabel });

            this.edgeSideLabel.AutoSize = true;
            this.edgeSideLabel.Location = new System.Drawing.Point(14, 28);
            this.edgeSideLabel.Text = "检测边：";

            this.edgeBothRadio.AutoSize = true;
            this.edgeBothRadio.Location = new System.Drawing.Point(90, 26);
            this.edgeBothRadio.Text = "首列+尾列";
            this.edgeBothRadio.Checked = true;

            this.edgeFirstRadio.AutoSize = true;
            this.edgeFirstRadio.Location = new System.Drawing.Point(200, 26);
            this.edgeFirstRadio.Text = "仅首列";

            this.edgeLastRadio.AutoSize = true;
            this.edgeLastRadio.Location = new System.Drawing.Point(280, 26);
            this.edgeLastRadio.Text = "仅尾列";

            this.edgeThreshLabel.AutoSize = true;
            this.edgeThreshLabel.Location = new System.Drawing.Point(14, 68);
            this.edgeThreshLabel.Text = "相似度阈值：";

            this.edgeThreshValue.Location = new System.Drawing.Point(110, 65);
            this.edgeThreshValue.Size = new System.Drawing.Size(70, 31);
            this.edgeThreshValue.Minimum = 1;
            this.edgeThreshValue.Maximum = 50;
            this.edgeThreshValue.Value = 8;
            this.edgeThreshValue.DecimalPlaces = 1;
            this.edgeThreshValue.Increment = new decimal(new int[] { 5, 0, 0, 65536 });

            this.minWidthLabel.AutoSize = true;
            this.minWidthLabel.Location = new System.Drawing.Point(200, 68);
            this.minWidthLabel.Text = "最小宽度(px)：";

            this.minWidthValue.Location = new System.Drawing.Point(320, 65);
            this.minWidthValue.Size = new System.Drawing.Size(80, 31);
            this.minWidthValue.Minimum = 10;
            this.minWidthValue.Maximum = 2000;
            this.minWidthValue.Value = 100;

            this.detectButton.Location = new System.Drawing.Point(14, 108);
            this.detectButton.Size = new System.Drawing.Size(140, 34);
            this.detectButton.Text = "检测分割线";
            this.detectButton.Click += new System.EventHandler(this.DetectButton_Click);

            this.cutCountLabel.AutoSize = true;
            this.cutCountLabel.Location = new System.Drawing.Point(170, 115);
            this.cutCountLabel.ForeColor = System.Drawing.Color.DodgerBlue;
            this.cutCountLabel.Text = "";

            // ── bgGroup ──
            this.bgGroup.Location = new System.Drawing.Point(12, 175);
            this.bgGroup.Size = new System.Drawing.Size(480, 220);
            this.bgGroup.Text = "差分去背";
            this.bgGroup.Controls.AddRange(new System.Windows.Forms.Control[] {
                noBgRadio, maskModeRadio, colorModeRadio, maskPanel, colorPanel });

            this.noBgRadio.AutoSize = true;
            this.noBgRadio.Location = new System.Drawing.Point(14, 28);
            this.noBgRadio.Text = "不去背（差分已有透明通道）";
            this.noBgRadio.Checked = true;

            this.maskModeRadio.AutoSize = true;
            this.maskModeRadio.Location = new System.Drawing.Point(14, 60);
            this.maskModeRadio.Text = "立绘透明通道掩码去背（推荐）";
            this.maskModeRadio.CheckedChanged += new System.EventHandler(this.MaskModeRadio_CheckedChanged);

            this.colorModeRadio.AutoSize = true;
            this.colorModeRadio.Location = new System.Drawing.Point(14, 150);
            this.colorModeRadio.Text = "颜色去背（按背景色）";
            this.colorModeRadio.CheckedChanged += new System.EventHandler(this.ColorModeRadio_CheckedChanged);

            // maskPanel
            this.maskPanel.Location = new System.Drawing.Point(30, 85);
            this.maskPanel.Size = new System.Drawing.Size(440, 60);
            this.maskPanel.Enabled = false;
            this.maskPanel.Controls.AddRange(new System.Windows.Forms.Control[] {
                alphaThreshLabel, alphaThreshValue, featherLabel, featherValue, alphaThreshTip });

            this.alphaThreshLabel.AutoSize = true;
            this.alphaThreshLabel.Location = new System.Drawing.Point(0, 6);
            this.alphaThreshLabel.Text = "Alpha阈值：";

            this.alphaThreshValue.Location = new System.Drawing.Point(90, 3);
            this.alphaThreshValue.Size = new System.Drawing.Size(65, 31);
            this.alphaThreshValue.Minimum = 0;
            this.alphaThreshValue.Maximum = 254;
            this.alphaThreshValue.Value = 128;

            this.featherLabel.AutoSize = true;
            this.featherLabel.Location = new System.Drawing.Point(175, 6);
            this.featherLabel.Text = "羽化半径：";

            this.featherValue.Location = new System.Drawing.Point(260, 3);
            this.featherValue.Size = new System.Drawing.Size(55, 31);
            this.featherValue.Minimum = 0;
            this.featherValue.Maximum = 8;
            this.featherValue.Value = 1;

            this.alphaThreshTip.AutoSize = true;
            this.alphaThreshTip.Location = new System.Drawing.Point(0, 36);
            this.alphaThreshTip.ForeColor = System.Drawing.SystemColors.GrayText;
            this.alphaThreshTip.Text = "阈值调高→去除更多边缘杂色；羽化→边缘更柔和";

            // colorPanel
            this.colorPanel.Location = new System.Drawing.Point(30, 175);
            this.colorPanel.Size = new System.Drawing.Size(440, 36);
            this.colorPanel.Enabled = false;
            this.colorPanel.Controls.AddRange(new System.Windows.Forms.Control[] {
                colorDegreeLabel, colorDegreeValue });

            this.colorDegreeLabel.AutoSize = true;
            this.colorDegreeLabel.Location = new System.Drawing.Point(0, 6);
            this.colorDegreeLabel.Text = "去除程度：";

            this.colorDegreeValue.Location = new System.Drawing.Point(90, 3);
            this.colorDegreeValue.Size = new System.Drawing.Size(70, 31);
            this.colorDegreeValue.Minimum = 1;
            this.colorDegreeValue.Maximum = 100;
            this.colorDegreeValue.Value = 30;

            // ── previewGroup ──
            this.previewGroup.Location = new System.Drawing.Point(12, 405);
            this.previewGroup.Size = new System.Drawing.Size(480, 200);
            this.previewGroup.Text = "F图分割预览（蓝线为切割点）";
            this.previewGroup.Controls.Add(this.previewPanel);

            this.previewPanel.Location = new System.Drawing.Point(6, 24);
            this.previewPanel.Size = new System.Drawing.Size(468, 168);
            this.previewPanel.AutoScroll = true;
            this.previewPanel.Controls.Add(this.sheetPreview);
            this.previewPanel.Tag = null;

            this.sheetPreview.Location = new System.Drawing.Point(0, 0);
            this.sheetPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;

            // ── Buttons ──
            this.confirmButton.Location = new System.Drawing.Point(270, 615);
            this.confirmButton.Size = new System.Drawing.Size(100, 34);
            this.confirmButton.Text = "确认分割";
            this.confirmButton.Click += new System.EventHandler(this.ConfirmButton_Click);

            this.cancelButton.Location = new System.Drawing.Point(385, 615);
            this.cancelButton.Size = new System.Drawing.Size(100, 34);
            this.cancelButton.Text = "取消";
            this.cancelButton.Click += new System.EventHandler(this.CancelButton_Click);

            // ── Form ──
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(504, 662);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "F图分割与去背";
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                splitGroup, bgGroup, previewGroup, confirmButton, cancelButton });

            this.splitGroup.ResumeLayout(false);
            this.splitGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.minWidthValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.edgeThreshValue)).EndInit();
            this.bgGroup.ResumeLayout(false);
            this.bgGroup.PerformLayout();
            this.maskPanel.ResumeLayout(false);
            this.maskPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.alphaThreshValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.featherValue)).EndInit();
            this.colorPanel.ResumeLayout(false);
            this.colorPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.colorDegreeValue)).EndInit();
            this.previewGroup.ResumeLayout(false);
            this.previewPanel.ResumeLayout(false);
            this.previewPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sheetPreview)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.GroupBox splitGroup;
        private System.Windows.Forms.Label edgeSideLabel;
        private System.Windows.Forms.RadioButton edgeBothRadio;
        private System.Windows.Forms.RadioButton edgeFirstRadio;
        private System.Windows.Forms.RadioButton edgeLastRadio;
        private System.Windows.Forms.Label edgeThreshLabel;
        private System.Windows.Forms.NumericUpDown edgeThreshValue;
        private System.Windows.Forms.Label minWidthLabel;
        private System.Windows.Forms.NumericUpDown minWidthValue;
        private System.Windows.Forms.Button detectButton;
        private System.Windows.Forms.Label cutCountLabel;
        private System.Windows.Forms.GroupBox bgGroup;
        private System.Windows.Forms.RadioButton noBgRadio;
        private System.Windows.Forms.RadioButton maskModeRadio;
        private System.Windows.Forms.RadioButton colorModeRadio;
        private System.Windows.Forms.Panel maskPanel;
        private System.Windows.Forms.Label alphaThreshLabel;
        private System.Windows.Forms.NumericUpDown alphaThreshValue;
        private System.Windows.Forms.Label featherLabel;
        private System.Windows.Forms.NumericUpDown featherValue;
        private System.Windows.Forms.Label alphaThreshTip;
        private System.Windows.Forms.Panel colorPanel;
        private System.Windows.Forms.Label colorDegreeLabel;
        private System.Windows.Forms.NumericUpDown colorDegreeValue;
        private System.Windows.Forms.GroupBox previewGroup;
        private System.Windows.Forms.Panel previewPanel;
        private System.Windows.Forms.PictureBox sheetPreview;
        private System.Windows.Forms.Button confirmButton;
        private System.Windows.Forms.Button cancelButton;
    }
}
