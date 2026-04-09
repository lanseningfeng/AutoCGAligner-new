using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutoCGAligner
{
    public partial class BatchWin : Form
    {
        public BatchWin()
        {
            InitializeComponent();
            baseFullPath = new Dictionary<string, string>();
            diffFullPath = new Dictionary<string, Dictionary<string, string>>();
            baseToDiff = new Dictionary<string, ArrayList>();
        }

        public int initStep = 20;
        public int stepDivisor = 10;
        public int extScale = 2;
        private readonly Dictionary<string, string> baseFullPath;
        private readonly Dictionary<string, Dictionary<string, string>> diffFullPath;
        private readonly Dictionary<string, ArrayList> baseToDiff;
        private Bitmap baseImage;
        private Bitmap diffImage;
        private Color[,] baseColors;
        private Bitmap resultImage;

        private void ClearLabel_CheckedChanged(object sender, EventArgs e)
        {
            degreeLabel.Enabled = !degreeLabel.Enabled;
            degreeValue.Enabled = !degreeValue.Enabled;
        }

        private void AlignAdvanced_Click(object sender, EventArgs e)
        {
            AdvancedWin aw = new AdvancedWin((initStep, stepDivisor, extScale) =>
            {
                this.initStep = initStep;
                this.stepDivisor = stepDivisor;
                this.extScale = extScale;
                if (speedMode.Checked)
                    speedMode.Checked = false;
                else if (precisionMode.Checked)
                    precisionMode.Checked = false;
            });
            aw.SetMaximum(50, 30);
            aw.SetValue(initStep, stepDivisor, extScale);
            aw.ShowDialog(this);
            aw.Dispose();
        }

        private void OpenFolder_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog(this) == DialogResult.OK)
                savePath.Text = fbd.SelectedPath;
            fbd.Dispose();
        }

        private bool CreateFolder(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                MessageBox.Show("请指定保存路径！", "",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!Directory.Exists(path))
            {
                if (MessageBox.Show("当前文件夹不存在，是否新建文件夹？", "",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Information) == DialogResult.OK)
                {
                    string[] folders = path.Split('\\');
                    string fpath = "";
                    foreach (string folder in folders)
                    {
                        fpath += folder + "/";
                        if (Directory.Exists(fpath))
                            continue;
                        try
                        {
                            Directory.CreateDirectory(fpath);
                        }
                        catch
                        {
                            MessageBox.Show("路径名称不合法！", "",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                    }
                }
                if (!Directory.Exists(path))
                {
                    MessageBox.Show("新建文件夹失败！", "",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                return true;
            }
            return true;
        }

        private void SavePath_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
                CreateFolder(savePath.Text);
        }

        private void ConfirmButton_Click(object sender, EventArgs e)
        {
            if (!CreateFolder(savePath.Text))
                return;

            BatchAlignWin baw = new BatchAlignWin();
            baw.baseBar.Maximum = baseFullPath.Count;
            baw.baseProgress.Text = $"0 / {baw.baseBar.Maximum}";

            Task t1 = Task.Run(() =>
            {
                foreach (string bpath in baseFullPath.Values)
                {
                    string baseName = Path.GetFileName(bpath);
                    try
                    {
                        baseImage = new Bitmap(Image.FromFile(bpath));
                        baseColors = Program.BitmapToColors(baseImage);
                    }
                    catch
                    {
                        if (MessageBox.Show($"{baseName}读取失败，是否跳过该文件？", "",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning) == DialogResult.Yes)
                            continue;
                        else
                        {
                            baw.Close();
                            return;
                        }
                    }

                    Invoke(new Action(() =>
                    {
                        baw.diffBar.Value = 0;
                        baw.diffBar.Maximum = diffFullPath[baseName].Count;
                        baw.diffProgress.Text = $"0 / {baw.diffBar.Maximum}";
                    }));

                    foreach (string dpath in diffFullPath[baseName].Values)
                    {
                        string diffName = Path.GetFileName(dpath);
                        Bitmap loadedDiff;
                        try
                        {
                            loadedDiff = new Bitmap(Image.FromFile(dpath));
                        }
                        catch
                        {
                            if (MessageBox.Show($"{diffName}读取失败，是否跳过该文件？", "",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning) == DialogResult.Yes)
                                continue;
                            else
                            {
                                baw.Close();
                                return;
                            }
                        }

                        // ── 判断是否为F图，决定分割方式 ──
                        List<Bitmap> tilesToProcess;

                        if (spriteSheetCheck.Checked)
                        {
                            // F图模式：边缘列检测分割
                            float thresh = (float)edgeThreshBatch.Value;
                            int minW = (int)minWidthBatch.Value;
                            int edgeSide = edgeSideBatch.SelectedIndex; // 0=both,1=first,2=last

                            List<int> cuts = Program.DetectSpriteSheetCuts(
                                loadedDiff, thresh, minW, edgeSide);
                            tilesToProcess = Program.SplitSpriteSheet(loadedDiff, cuts);
                        }
                        else
                        {
                            // 单张差分模式
                            tilesToProcess = new List<Bitmap> { loadedDiff };
                        }

                        Invoke(new Action(() =>
                        {
                            baw.diffBar.Maximum = diffFullPath[baseName].Count * tilesToProcess.Count;
                        }));

                        string diffBase = Path.GetFileNameWithoutExtension(diffName);

                        for (int ti = 0; ti < tilesToProcess.Count; ti++)
                        {
                            if (baw.cts.IsCancellationRequested)
                            {
                                baw.Close();
                                return;
                            }

                            diffImage = tilesToProcess[ti];

                            // ── 去背 ──
                            if (maskRemovalCheck.Checked)
                            {
                                // 先对齐，再套掩码（对齐完才知道偏移量）
                                // 这里先做初步对齐
                            }
                            else if (clearLabel.Checked)
                            {
                                // 颜色去背（原有逻辑）
                                Dictionary<Color, int> numOfColor = Program.CountColors(diffImage);
                                Color bgColor = numOfColor.Aggregate((a, b) => a.Value > b.Value ? a : b).Key;
                                double ratio = (double)degreeValue.Value / (double)degreeValue.Maximum;
                                Program.ClearColor(ref diffImage, bgColor,
                                    (int)(ratio * ratio * Program.MaxPixelDis));
                            }

                            // ── 对齐 ──
                            Color[,] border = Program.GetBorder(diffImage, out int npixels);
                            if (!Program.AlignImage(baseColors, border,
                                out int x, out int y, out long dis,
                                initStep, stepDivisor, extScale,
                                baw.alignBar, baw.cts, this, null))
                                return;

                            // ── 掩码去背（对齐后应用，偏移量已知）──
                            if (maskRemovalCheck.Checked)
                            {
                                int alphaThresh = (int)alphaThreshBatch.Value;
                                int featherR = (int)featherBatch.Value;
                                diffImage = Program.ApplyAlphaMask(
                                    diffImage, baseImage, x, y, alphaThresh, featherR);
                            }

                            // ── 合成保存 ──
                            resultImage = new Bitmap(baseImage);
                            Graphics g = Graphics.FromImage(resultImage);
                            g.DrawImage(diffImage, x, y);
                            g.Dispose();

                            string tileSuffix = tilesToProcess.Count > 1
                                ? $"_f{ti + 1:D3}" : "";
                            string outName = Path.GetFileNameWithoutExtension(baseName)
                                + "+" + diffBase + tileSuffix + ".png";
                            resultImage.Save(Path.Combine(savePath.Text, outName));

                            Invoke(new Action(() =>
                            {
                                baw.diffBar.Value = Math.Min(baw.diffBar.Value + 1, baw.diffBar.Maximum);
                                baw.diffProgress.Text = $"{baw.diffBar.Value} / {baw.diffBar.Maximum}";
                            }));
                        }
                    }

                    Invoke(new Action(() =>
                    {
                        baw.baseProgress.Text = $"{++baw.baseBar.Value} / {baw.baseBar.Maximum}";
                    }));
                }

                Invoke(new Action(() => baw.Close()));
                MessageBox.Show("合成结束！", "",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            });

            Task t2 = Task.Run(() =>
            {
                while (!baw.cts.IsCancellationRequested)
                {
                    Thread.Sleep(100);
                    Invoke(new Action(() =>
                    {
                        baw.alignProgress.Text = ((double)baw.alignBar.Value /
                        Math.Max(1, baw.alignBar.Maximum) * 100).ToString("f2") + "%";
                    }));
                }
            });

            baw.ShowDialog(this);
            baw.Dispose();
        }

        private void SpeedMode_CheckedChanged(object sender, EventArgs e)
        {
            if (speedMode.Checked)
            {
                initStep = 20;
                stepDivisor = 10;
                extScale = 2;
            }
        }

        private void PrecisionMode_CheckedChanged(object sender, EventArgs e)
        {
            if (precisionMode.Checked)
            {
                initStep = 1;
                stepDivisor = 3;
                extScale = 1;
            }
        }

        private void BaseFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            diffFiles.Items.Clear();
            if (!string.IsNullOrEmpty(baseFiles.Text))
                foreach (string file in baseToDiff[baseFiles.Text])
                    diffFiles.Items.Add(file);
        }

        private void BaseFiles_DoubleClick(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "图片文件|*.png;*.bmp;*.jpg;*.jpeg;*.tif;*.tiff"
            };
            if (ofd.ShowDialog() == DialogResult.OK)
                LoadFiles(ofd.FileNames, true);
            ofd.Dispose();
        }

        private void DiffFiles_DoubleClick(object sender, EventArgs e)
        {
            if (!CheckBaseSelected())
                return;
            OpenFileDialog ofd = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "图片文件|*.png;*.bmp;*.jpg;*.jpeg;*.tif;*.tiff"
            };
            if (ofd.ShowDialog() == DialogResult.OK)
                LoadFiles(ofd.FileNames, false);
            ofd.Dispose();
        }

        private void FilesDragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
        }

        private void BaseFiles_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                LoadFiles((string[])e.Data.GetData(DataFormats.FileDrop), true);
        }

        private void DiffFiles_DragDrop(object sender, DragEventArgs e)
        {
            if (!CheckBaseSelected())
                return;
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                LoadFiles((string[])e.Data.GetData(DataFormats.FileDrop), false);
        }

        private void LoadFiles(string[] paths, bool isBaseFiles)
        {
            foreach (string path in paths)
                if (File.Exists(path))
                    if (isBaseFiles)
                        LoadBaseFile(path);
                    else
                        LoadDiffFile(path);
                else if (Directory.Exists(path))
                    if (MessageBox.Show($"是否读取文件夹{path}中的所有文件？", "",
                        MessageBoxButtons.OKCancel,
                        MessageBoxIcon.Information) == DialogResult.OK)
                    {
                        DirectoryInfo info = new DirectoryInfo(path);
                        foreach (FileInfo file in info.GetFiles())
                            if (isBaseFiles)
                                LoadBaseFile(file.FullName);
                            else
                                LoadDiffFile(file.FullName);
                    }
            CheckFiles();
        }

        private void LoadBaseFile(string path)
        {
            string fileName = Path.GetFileName(path);
            if (!baseFiles.Items.Contains(fileName))
            {
                baseFullPath.Add(fileName, path);
                diffFullPath.Add(fileName, new Dictionary<string, string>());
                baseToDiff.Add(fileName, new ArrayList());
                baseFiles.Items.Add(fileName);
            }
        }

        private void LoadDiffFile(string path)
        {
            string fileName = Path.GetFileName(path);
            if (!diffFiles.Items.Contains(fileName))
            {
                string baseName = baseFiles.Text;
                diffFullPath[baseName].Add(fileName, path);
                baseToDiff[baseName].Add(fileName);
                diffFiles.Items.Add(fileName);
            }
        }

        private bool CheckBaseSelected()
        {
            if (string.IsNullOrEmpty(baseFiles.Text))
            {
                MessageBox.Show("请先选择对应的CG背景！", "",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void BaseFiles_KeyPress(object sender, KeyPressEventArgs e)
        {
            string baseName = baseFiles.Text;
            if (!string.IsNullOrEmpty(baseName) && e.KeyChar == '\b')
            {
                baseFullPath.Remove(baseName);
                diffFullPath.Remove(baseName);
                baseToDiff.Remove(baseName);
                baseFiles.Items.Remove(baseName);
                CheckFiles();
            }
        }

        private void DiffFiles_KeyPress(object sender, KeyPressEventArgs e)
        {
            string diffName = diffFiles.Text;
            if (!string.IsNullOrEmpty(diffName) && e.KeyChar == '\b')
            {
                string baseName = baseFiles.Text;
                diffFullPath[baseName].Remove(diffName);
                baseToDiff[baseName].Remove(diffName);
                diffFiles.Items.Remove(diffName);
                CheckFiles();
            }
        }

        private void CheckFiles()
        {
            confirmButton.Enabled = false;
            if (baseToDiff.Count > 0)
            {
                foreach (string baseFile in baseToDiff.Keys)
                    if (baseToDiff[baseFile].Count == 0)
                        return;
                confirmButton.Enabled = true;
            }
        }

        private void SpriteSheetCheck_CheckedChanged(object sender, EventArgs e)
        {
            spriteSheetPanel.Enabled = spriteSheetCheck.Checked;
        }

        private void MaskRemovalCheck_CheckedChanged(object sender, EventArgs e)
        {
            maskRemovalPanel.Enabled = maskRemovalCheck.Checked;
            // 使用掩码时禁用颜色去背，两者互斥
            if (maskRemovalCheck.Checked)
            {
                clearLabel.Checked = false;
                clearLabel.Enabled = false;
                degreeLabel.Enabled = false;
                degreeValue.Enabled = false;
            }
            else
            {
                clearLabel.Enabled = true;
            }
        }

        private void BatchWin_HelpButtonClicked(object sender, CancelEventArgs e)
        {
            e.Cancel = true;
            MessageBox.Show(
                "添加图片：双击白框或直接拖动\n" +
                "移除图片：选中后按Backspace\n\n" +
                "F图分割：勾选后自动将横向差分图按帧分割\n" +
                "掩码去背：对齐完成后以立绘透明通道精确去除杂色",
                "帮助", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
