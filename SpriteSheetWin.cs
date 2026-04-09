using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace AutoCGAligner
{
    /// <summary>
    /// F图（差分横图）分割与去背窗口。
    /// 支持两种模式：
    ///   1. 边缘列像素检测分割（自动识别分割线）
    ///   2. 按立绘透明通道掩码去除背景（精确去杂色）
    /// </summary>
    public partial class SpriteSheetWin : Form
    {
        // ── 回调：用户确认后把处理好的差分列表返回给调用方 ──
        private readonly Action<List<Bitmap>> callback;

        // ── 数据 ──
        private Bitmap sheetImage;          // 原始F图
        private Bitmap baseImage;           // 立绘P图（用于掩码模式）
        private List<Bitmap> splitTiles;    // 分割结果

        // ── 预览缩放比 ──
        private float previewScale = 1f;

        public SpriteSheetWin(Bitmap sheet, Bitmap portrait, Action<List<Bitmap>> onConfirm)
        {
            InitializeComponent();
            sheetImage = sheet;
            baseImage = portrait;
            callback = onConfirm;

            // 如果没有立绘，禁用掩码模式
            if (baseImage == null)
            {
                maskModeRadio.Enabled = false;
                maskModeRadio.Text = "立绘掩码去背（需先加载立绘）";
            }

            DrawSheetPreview(null);
        }

        // ────────────────────────────────────────────────────────────────────
        // 分割预览
        // ────────────────────────────────────────────────────────────────────
        private void DetectButton_Click(object sender, EventArgs e)
        {
            int minW = (int)minWidthValue.Value;
            float thresh = (float)edgeThreshValue.Value;

            List<int> cuts = Program.DetectSpriteSheetCuts(
                sheetImage, thresh, minW,
                edgeBothRadio.Checked ? 0 : edgeFirstRadio.Checked ? 1 : 2);

            cutCountLabel.Text = $"检测到 {cuts.Count - 1} 张差分";
            DrawSheetPreview(cuts);

            // 存到 tag 供 Confirm 使用
            previewPanel.Tag = cuts;
        }

        private void DrawSheetPreview(List<int> cuts)
        {
            int maxW = previewPanel.Width - 4;
            previewScale = Math.Min(1f, (float)maxW / sheetImage.Width);
            int pw = (int)(sheetImage.Width * previewScale);
            int ph = (int)(sheetImage.Height * previewScale);

            Bitmap bmp = new Bitmap(pw, ph);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.DrawImage(sheetImage, 0, 0, pw, ph);
                if (cuts != null)
                {
                    using (Pen pen = new Pen(Color.DeepSkyBlue, 1.5f))
                    {
                        for (int i = 1; i < cuts.Count - 1; i++)
                        {
                            int sx = (int)(cuts[i] * previewScale);
                            g.DrawLine(pen, sx, 0, sx, ph);
                        }
                    }
                }
            }
            sheetPreview.Image?.Dispose();
            sheetPreview.Image = bmp;
            sheetPreview.Size = new Size(pw, ph);
        }

        // ────────────────────────────────────────────────────────────────────
        // 确认分割 & 去背
        // ────────────────────────────────────────────────────────────────────
        private void ConfirmButton_Click(object sender, EventArgs e)
        {
            // 1. 获取分割线
            List<int> cuts = previewPanel.Tag as List<int>;
            if (cuts == null || cuts.Count < 2)
            {
                MessageBox.Show("请先点击「检测分割线」！", "",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. 分割图块
            splitTiles = Program.SplitSpriteSheet(sheetImage, cuts);

            // 3. 去背
            if (noBgRadio.Checked)
            {
                // 不去背，直接返回（差分本身已经是透明的）
            }
            else if (maskModeRadio.Checked && baseImage != null)
            {
                int alphaThresh = (int)alphaThreshValue.Value;
                int featherR = (int)featherValue.Value;
                for (int i = 0; i < splitTiles.Count; i++)
                    splitTiles[i] = Program.ApplyAlphaMask(splitTiles[i], baseImage,
                        0, 0, alphaThresh, featherR);
                // 注：X/Y偏移由外部对齐后再用，这里先做完整掩码
                // 实际使用时对齐完再套掩码更准，见 MainWin 中的集成方式
            }
            else if (colorModeRadio.Checked)
            {
                // 颜色去背：取每帧四角众数作为背景色
                int dist = (int)((double)colorDegreeValue.Value / colorDegreeValue.Maximum
                                 * (double)colorDegreeValue.Maximum / colorDegreeValue.Maximum
                                 * Program.MaxPixelDis);
                // 用 ratio^2 * MaxPixelDis（和原 ClearColorWin 一致）
                double ratio = (double)colorDegreeValue.Value / colorDegreeValue.Maximum;
                int distance = (int)(ratio * ratio * Program.MaxPixelDis);
                for (int i = 0; i < splitTiles.Count; i++)
                {
                    Bitmap tile = splitTiles[i];
                    var numOfColor = Program.CountColors(tile);
                    Color bgColor = Color.White;
                    int maxCount = 0;
                    foreach (var kv in numOfColor)
                        if (kv.Value > maxCount) { maxCount = kv.Value; bgColor = kv.Key; }
                    Program.ClearColor(ref tile, bgColor, distance);
                    splitTiles[i] = tile;
                }
            }

            callback(splitTiles);
            Close();
        }

        private void CancelButton_Click(object sender, EventArgs e) => Close();

        // ────────────────────────────────────────────────────────────────────
        // UI 联动
        // ────────────────────────────────────────────────────────────────────
        private void MaskModeRadio_CheckedChanged(object sender, EventArgs e)
        {
            maskPanel.Enabled = maskModeRadio.Checked;
        }

        private void ColorModeRadio_CheckedChanged(object sender, EventArgs e)
        {
            colorPanel.Enabled = colorModeRadio.Checked;
        }
    }
}
