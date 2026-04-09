namespace AutoCGAligner
{
    partial class BatchWin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BatchWin));
            this.baseFiles = new System.Windows.Forms.ListBox();
            this.diffFiles = new System.Windows.Forms.ListBox();
            this.baseFilesLabel = new System.Windows.Forms.Label();
            this.diffFilesLabel = new System.Windows.Forms.Label();
            this.fileBox = new System.Windows.Forms.GroupBox();
            this.alignBox = new System.Windows.Forms.GroupBox();
            this.alignAdvanced = new System.Windows.Forms.Button();
            this.precisionMode = new System.Windows.Forms.RadioButton();
            this.speedMode = new System.Windows.Forms.RadioButton();
            this.diffProcess = new System.Windows.Forms.GroupBox();
            this.degreeValue = new System.Windows.Forms.NumericUpDown();
            this.degreeLabel = new System.Windows.Forms.Label();
            this.clearLabel = new System.Windows.Forms.CheckBox();
            this.pathPanel = new System.Windows.Forms.GroupBox();
            this.savePath = new System.Windows.Forms.TextBox();
            this.openFolder = new System.Windows.Forms.Button();
            this.confirmButton = new System.Windows.Forms.Button();
            this.fileBox.SuspendLayout();
            this.alignBox.SuspendLayout();
            this.diffProcess.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.degreeValue)).BeginInit();
            this.pathPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // baseFiles
            // 
            this.baseFiles.AllowDrop = true;
            this.baseFiles.FormattingEnabled = true;
            this.baseFiles.ItemHeight = 24;
            this.baseFiles.Location = new System.Drawing.Point(20, 54);
            this.baseFiles.Name = "baseFiles";
            this.baseFiles.Size = new System.Drawing.Size(200, 196);
            this.baseFiles.TabIndex = 1;
            this.baseFiles.SelectedIndexChanged += new System.EventHandler(this.BaseFiles_SelectedIndexChanged);
            this.baseFiles.DragDrop += new System.Windows.Forms.DragEventHandler(this.BaseFiles_DragDrop);
            this.baseFiles.DragEnter += new System.Windows.Forms.DragEventHandler(this.FilesDragEnter);
            this.baseFiles.DoubleClick += new System.EventHandler(this.BaseFiles_DoubleClick);
            this.baseFiles.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.BaseFiles_KeyPress);
            // 
            // diffFiles
            // 
            this.diffFiles.AllowDrop = true;
            this.diffFiles.FormattingEnabled = true;
            this.diffFiles.ItemHeight = 24;
            this.diffFiles.Location = new System.Drawing.Point(242, 54);
            this.diffFiles.Name = "diffFiles";
            this.diffFiles.Size = new System.Drawing.Size(200, 196);
            this.diffFiles.TabIndex = 3;
            this.diffFiles.DragDrop += new System.Windows.Forms.DragEventHandler(this.DiffFiles_DragDrop);
            this.diffFiles.DragEnter += new System.Windows.Forms.DragEventHandler(this.FilesDragEnter);
            this.diffFiles.DoubleClick += new System.EventHandler(this.DiffFiles_DoubleClick);
            this.diffFiles.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.DiffFiles_KeyPress);
            // 
            // baseFilesLabel
            // 
            this.baseFilesLabel.AutoSize = true;
            this.baseFilesLabel.Location = new System.Drawing.Point(16, 27);
            this.baseFilesLabel.Name = "baseFilesLabel";
            this.baseFilesLabel.Size = new System.Drawing.Size(107, 24);
            this.baseFilesLabel.TabIndex = 0;
            this.baseFilesLabel.Text = "CG（背景）";
            // 
            // diffFilesLabel
            // 
            this.diffFilesLabel.AutoSize = true;
            this.diffFilesLabel.Location = new System.Drawing.Point(238, 27);
            this.diffFilesLabel.Name = "diffFilesLabel";
            this.diffFilesLabel.Size = new System.Drawing.Size(107, 24);
            this.diffFilesLabel.TabIndex = 2;
            this.diffFilesLabel.Text = "CG（差分）";
            // 
            // fileBox
            // 
            this.fileBox.Controls.Add(this.baseFiles);
            this.fileBox.Controls.Add(this.diffFilesLabel);
            this.fileBox.Controls.Add(this.diffFiles);
            this.fileBox.Controls.Add(this.baseFilesLabel);
            this.fileBox.Location = new System.Drawing.Point(12, 17);
            this.fileBox.Name = "fileBox";
            this.fileBox.Size = new System.Drawing.Size(462, 271);
            this.fileBox.TabIndex = 0;
            this.fileBox.TabStop = false;
            this.fileBox.Text = "图片文件";
            // 
            // alignBox
            // 
            this.alignBox.Controls.Add(this.alignAdvanced);
            this.alignBox.Controls.Add(this.precisionMode);
            this.alignBox.Controls.Add(this.speedMode);
            this.alignBox.Location = new System.Drawing.Point(12, 294);
            this.alignBox.Name = "alignBox";
            this.alignBox.Size = new System.Drawing.Size(462, 77);
            this.alignBox.TabIndex = 1;
            this.alignBox.TabStop = false;
            this.alignBox.Text = "对齐";
            // 
            // alignAdvanced
            // 
            this.alignAdvanced.Location = new System.Drawing.Point(305, 27);
            this.alignAdvanced.Name = "alignAdvanced";
            this.alignAdvanced.Size = new System.Drawing.Size(123, 34);
            this.alignAdvanced.TabIndex = 2;
            this.alignAdvanced.Text = "高级设置";
            this.alignAdvanced.UseVisualStyleBackColor = true;
            this.alignAdvanced.Click += new System.EventHandler(this.AlignAdvanced_Click);
            // 
            // precisionMode
            // 
            this.precisionMode.AutoSize = true;
            this.precisionMode.Location = new System.Drawing.Point(167, 30);
            this.precisionMode.Name = "precisionMode";
            this.precisionMode.Size = new System.Drawing.Size(107, 28);
            this.precisionMode.TabIndex = 1;
            this.precisionMode.Text = "精确模式";
            this.precisionMode.UseVisualStyleBackColor = true;
            this.precisionMode.CheckedChanged += new System.EventHandler(this.PrecisionMode_CheckedChanged);
            // 
            // speedMode
            // 
            this.speedMode.AutoSize = true;
            this.speedMode.Checked = true;
            this.speedMode.Location = new System.Drawing.Point(38, 30);
            this.speedMode.Name = "speedMode";
            this.speedMode.Size = new System.Drawing.Size(107, 28);
            this.speedMode.TabIndex = 0;
            this.speedMode.TabStop = true;
            this.speedMode.Text = "快速模式";
            this.speedMode.UseVisualStyleBackColor = true;
            this.speedMode.CheckedChanged += new System.EventHandler(this.SpeedMode_CheckedChanged);
            // 
            // diffProcess
            // 
            this.diffProcess.Controls.Add(this.degreeValue);
            this.diffProcess.Controls.Add(this.degreeLabel);
            this.diffProcess.Controls.Add(this.clearLabel);
            this.diffProcess.Location = new System.Drawing.Point(12, 377);
            this.diffProcess.Name = "diffProcess";
            this.diffProcess.Size = new System.Drawing.Size(462, 77);
            this.diffProcess.TabIndex = 2;
            this.diffProcess.TabStop = false;
            this.diffProcess.Text = "差分处理";
            // 
            // degreeValue
            // 
            this.degreeValue.Enabled = false;
            this.degreeValue.Location = new System.Drawing.Point(305, 29);
            this.degreeValue.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.degreeValue.Name = "degreeValue";
            this.degreeValue.Size = new System.Drawing.Size(123, 31);
            this.degreeValue.TabIndex = 2;
            this.degreeValue.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // degreeLabel
            // 
            this.degreeLabel.AutoSize = true;
            this.degreeLabel.Enabled = false;
            this.degreeLabel.Location = new System.Drawing.Point(217, 32);
            this.degreeLabel.Name = "degreeLabel";
            this.degreeLabel.Size = new System.Drawing.Size(82, 24);
            this.degreeLabel.TabIndex = 1;
            this.degreeLabel.Text = "去除强度";
            // 
            // clearLabel
            // 
            this.clearLabel.AutoSize = true;
            this.clearLabel.Location = new System.Drawing.Point(38, 30);
            this.clearLabel.Name = "clearLabel";
            this.clearLabel.Size = new System.Drawing.Size(108, 28);
            this.clearLabel.TabIndex = 0;
            this.clearLabel.Text = "去除背景";
            this.clearLabel.UseVisualStyleBackColor = true;
            this.clearLabel.CheckedChanged += new System.EventHandler(this.ClearLabel_CheckedChanged);
            // 
            // pathPanel
            // 
            this.pathPanel.Controls.Add(this.savePath);
            this.pathPanel.Controls.Add(this.openFolder);
            this.pathPanel.Location = new System.Drawing.Point(12, 460);
            this.pathPanel.Name = "pathPanel";
            this.pathPanel.Size = new System.Drawing.Size(462, 77);
            this.pathPanel.TabIndex = 3;
            this.pathPanel.TabStop = false;
            this.pathPanel.Text = "保存路径";
            // 
            // savePath
            // 
            this.savePath.Location = new System.Drawing.Point(32, 29);
            this.savePath.Name = "savePath";
            this.savePath.Size = new System.Drawing.Size(258, 31);
            this.savePath.TabIndex = 0;
            this.savePath.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.SavePath_KeyPress);
            // 
            // openFolder
            // 
            this.openFolder.Location = new System.Drawing.Point(305, 27);
            this.openFolder.Name = "openFolder";
            this.openFolder.Size = new System.Drawing.Size(123, 34);
            this.openFolder.TabIndex = 1;
            this.openFolder.Text = "打开文件夹";
            this.openFolder.UseVisualStyleBackColor = true;
            this.openFolder.Click += new System.EventHandler(this.OpenFolder_Click);
            // 
            // confirmButton
            // 
            this.confirmButton.Enabled = false;
            this.confirmButton.Location = new System.Drawing.Point(187, 554);
            this.confirmButton.Name = "confirmButton";
            this.confirmButton.Size = new System.Drawing.Size(113, 34);
            this.confirmButton.TabIndex = 4;
            this.confirmButton.Text = "开始合成";
            this.confirmButton.UseVisualStyleBackColor = true;
            this.confirmButton.Click += new System.EventHandler(this.ConfirmButton_Click);
            // 
            // BatchWin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(486, 820);

            // ── F图分割 GroupBox ──
            this.spriteSheetGroup = new System.Windows.Forms.GroupBox();
            this.spriteSheetCheck = new System.Windows.Forms.CheckBox();
            this.spriteSheetPanel = new System.Windows.Forms.Panel();
            this.edgeSideBatchLabel = new System.Windows.Forms.Label();
            this.edgeSideBatch = new System.Windows.Forms.ComboBox();
            this.edgeThreshBatchLabel = new System.Windows.Forms.Label();
            this.edgeThreshBatch = new System.Windows.Forms.NumericUpDown();
            this.minWidthBatchLabel = new System.Windows.Forms.Label();
            this.minWidthBatch = new System.Windows.Forms.NumericUpDown();
            this.spriteSheetGroup.SuspendLayout();
            this.spriteSheetPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.edgeThreshBatch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.minWidthBatch)).BeginInit();

            this.spriteSheetGroup.Location = new System.Drawing.Point(12, 460);
            this.spriteSheetGroup.Size = new System.Drawing.Size(462, 130);
            this.spriteSheetGroup.Text = "F图分割（横向差分图）";
            this.spriteSheetGroup.Controls.Add(this.spriteSheetCheck);
            this.spriteSheetGroup.Controls.Add(this.spriteSheetPanel);

            this.spriteSheetCheck.AutoSize = true;
            this.spriteSheetCheck.Location = new System.Drawing.Point(14, 26);
            this.spriteSheetCheck.Text = "差分为横向F图，自动分割为多帧";
            this.spriteSheetCheck.CheckedChanged += new System.EventHandler(this.SpriteSheetCheck_CheckedChanged);

            this.spriteSheetPanel.Location = new System.Drawing.Point(14, 54);
            this.spriteSheetPanel.Size = new System.Drawing.Size(435, 64);
            this.spriteSheetPanel.Enabled = false;
            this.spriteSheetPanel.Controls.AddRange(new System.Windows.Forms.Control[] {
                edgeSideBatchLabel, edgeSideBatch, edgeThreshBatchLabel, edgeThreshBatch, minWidthBatchLabel, minWidthBatch });

            this.edgeSideBatchLabel.AutoSize = true;
            this.edgeSideBatchLabel.Location = new System.Drawing.Point(0, 6);
            this.edgeSideBatchLabel.Text = "检测边：";
            this.edgeSideBatch.Location = new System.Drawing.Point(68, 3);
            this.edgeSideBatch.Size = new System.Drawing.Size(110, 28);
            this.edgeSideBatch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.edgeSideBatch.Items.AddRange(new object[] { "首列+尾列", "仅首列", "仅尾列" });
            this.edgeSideBatch.SelectedIndex = 0;
            this.edgeThreshBatchLabel.AutoSize = true;
            this.edgeThreshBatchLabel.Location = new System.Drawing.Point(0, 38);
            this.edgeThreshBatchLabel.Text = "相似度阈值：";
            this.edgeThreshBatch.Location = new System.Drawing.Point(90, 35);
            this.edgeThreshBatch.Size = new System.Drawing.Size(65, 31);
            this.edgeThreshBatch.Minimum = 1; this.edgeThreshBatch.Maximum = 50; this.edgeThreshBatch.Value = 8;
            this.minWidthBatchLabel.AutoSize = true;
            this.minWidthBatchLabel.Location = new System.Drawing.Point(175, 38);
            this.minWidthBatchLabel.Text = "最小宽度(px)：";
            this.minWidthBatch.Location = new System.Drawing.Point(295, 35);
            this.minWidthBatch.Size = new System.Drawing.Size(80, 31);
            this.minWidthBatch.Minimum = 10; this.minWidthBatch.Maximum = 2000; this.minWidthBatch.Value = 100;

            // ── 掩码去背 GroupBox ──
            this.maskRemovalGroup = new System.Windows.Forms.GroupBox();
            this.maskRemovalCheck = new System.Windows.Forms.CheckBox();
            this.maskRemovalPanel = new System.Windows.Forms.Panel();
            this.alphaThreshBatchLabel = new System.Windows.Forms.Label();
            this.alphaThreshBatch = new System.Windows.Forms.NumericUpDown();
            this.featherBatchLabel = new System.Windows.Forms.Label();
            this.featherBatch = new System.Windows.Forms.NumericUpDown();
            this.maskRemovalTip = new System.Windows.Forms.Label();
            this.maskRemovalGroup.SuspendLayout();
            this.maskRemovalPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.alphaThreshBatch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.featherBatch)).BeginInit();

            this.maskRemovalGroup.Location = new System.Drawing.Point(12, 598);
            this.maskRemovalGroup.Size = new System.Drawing.Size(462, 110);
            this.maskRemovalGroup.Text = "立绘透明通道掩码去背（推荐）";
            this.maskRemovalGroup.Controls.Add(this.maskRemovalCheck);
            this.maskRemovalGroup.Controls.Add(this.maskRemovalPanel);

            this.maskRemovalCheck.AutoSize = true;
            this.maskRemovalCheck.Location = new System.Drawing.Point(14, 26);
            this.maskRemovalCheck.Text = "对齐后以立绘透明通道精确去除杂色背景";
            this.maskRemovalCheck.CheckedChanged += new System.EventHandler(this.MaskRemovalCheck_CheckedChanged);

            this.maskRemovalPanel.Location = new System.Drawing.Point(14, 54);
            this.maskRemovalPanel.Size = new System.Drawing.Size(435, 46);
            this.maskRemovalPanel.Enabled = false;
            this.maskRemovalPanel.Controls.AddRange(new System.Windows.Forms.Control[] {
                alphaThreshBatchLabel, alphaThreshBatch, featherBatchLabel, featherBatch, maskRemovalTip });

            this.alphaThreshBatchLabel.AutoSize = true;
            this.alphaThreshBatchLabel.Location = new System.Drawing.Point(0, 6);
            this.alphaThreshBatchLabel.Text = "Alpha阈值：";
            this.alphaThreshBatch.Location = new System.Drawing.Point(88, 3);
            this.alphaThreshBatch.Size = new System.Drawing.Size(65, 31);
            this.alphaThreshBatch.Minimum = 0; this.alphaThreshBatch.Maximum = 254; this.alphaThreshBatch.Value = 128;
            this.featherBatchLabel.AutoSize = true;
            this.featherBatchLabel.Location = new System.Drawing.Point(170, 6);
            this.featherBatchLabel.Text = "羽化半径：";
            this.featherBatch.Location = new System.Drawing.Point(255, 3);
            this.featherBatch.Size = new System.Drawing.Size(55, 31);
            this.featherBatch.Minimum = 0; this.featherBatch.Maximum = 8; this.featherBatch.Value = 1;
            this.maskRemovalTip.AutoSize = true;
            this.maskRemovalTip.Location = new System.Drawing.Point(0, 36);
            this.maskRemovalTip.ForeColor = System.Drawing.SystemColors.GrayText;
            this.maskRemovalTip.Text = "使用此选项时颜色去背将被禁用";

            // ── 更新 diffProcess 位置和 confirmButton 位置 ──
            this.diffProcess.Location = new System.Drawing.Point(12, 377);
            this.pathPanel.Location = new System.Drawing.Point(12, 714);
            this.confirmButton.Location = new System.Drawing.Point(187, 762);

            this.Controls.Add(this.maskRemovalGroup);
            this.Controls.Add(this.spriteSheetGroup);
            this.Controls.Add(this.confirmButton);
            this.Controls.Add(this.pathPanel);
            this.Controls.Add(this.diffProcess);
            this.Controls.Add(this.alignBox);
            this.Controls.Add(this.fileBox);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.HelpButton = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BatchWin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "批量合成";
            this.HelpButtonClicked += new System.ComponentModel.CancelEventHandler(this.BatchWin_HelpButtonClicked);
            this.fileBox.ResumeLayout(false);
            this.fileBox.PerformLayout();
            this.alignBox.ResumeLayout(false);
            this.alignBox.PerformLayout();
            this.diffProcess.ResumeLayout(false);
            this.diffProcess.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.degreeValue)).EndInit();
            this.pathPanel.ResumeLayout(false);
            this.pathPanel.PerformLayout();
            this.spriteSheetGroup.ResumeLayout(false);
            this.spriteSheetGroup.PerformLayout();
            this.spriteSheetPanel.ResumeLayout(false);
            this.spriteSheetPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.edgeThreshBatch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.minWidthBatch)).EndInit();
            this.maskRemovalGroup.ResumeLayout(false);
            this.maskRemovalGroup.PerformLayout();
            this.maskRemovalPanel.ResumeLayout(false);
            this.maskRemovalPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.alphaThreshBatch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.featherBatch)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox baseFiles;
        private System.Windows.Forms.ListBox diffFiles;
        private System.Windows.Forms.Label baseFilesLabel;
        private System.Windows.Forms.Label diffFilesLabel;
        private System.Windows.Forms.GroupBox fileBox;
        private System.Windows.Forms.GroupBox alignBox;
        private System.Windows.Forms.Button alignAdvanced;
        private System.Windows.Forms.RadioButton precisionMode;
        private System.Windows.Forms.RadioButton speedMode;
        private System.Windows.Forms.GroupBox diffProcess;
        private System.Windows.Forms.CheckBox clearLabel;
        private System.Windows.Forms.NumericUpDown degreeValue;
        private System.Windows.Forms.Label degreeLabel;
        private System.Windows.Forms.GroupBox pathPanel;
        private System.Windows.Forms.Button openFolder;
        private System.Windows.Forms.TextBox savePath;
        private System.Windows.Forms.Button confirmButton;
        // F图分割
        private System.Windows.Forms.GroupBox spriteSheetGroup;
        private System.Windows.Forms.CheckBox spriteSheetCheck;
        private System.Windows.Forms.Panel spriteSheetPanel;
        private System.Windows.Forms.Label edgeSideBatchLabel;
        private System.Windows.Forms.ComboBox edgeSideBatch;
        private System.Windows.Forms.Label edgeThreshBatchLabel;
        private System.Windows.Forms.NumericUpDown edgeThreshBatch;
        private System.Windows.Forms.Label minWidthBatchLabel;
        private System.Windows.Forms.NumericUpDown minWidthBatch;
        // 掩码去背
        private System.Windows.Forms.GroupBox maskRemovalGroup;
        private System.Windows.Forms.CheckBox maskRemovalCheck;
        private System.Windows.Forms.Panel maskRemovalPanel;
        private System.Windows.Forms.Label alphaThreshBatchLabel;
        private System.Windows.Forms.NumericUpDown alphaThreshBatch;
        private System.Windows.Forms.Label featherBatchLabel;
        private System.Windows.Forms.NumericUpDown featherBatch;
        private System.Windows.Forms.Label maskRemovalTip;
    }
}