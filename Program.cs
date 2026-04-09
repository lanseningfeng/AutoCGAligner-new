using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading;
using System.Windows.Forms;

namespace AutoCGAligner
{
    internal static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainWin());
        }

        /// <summary>
        /// 两个个像素点RGB向量的最大距离
        /// </summary>
        public static int MaxPixelDis = 255 * 255 * 3;

        /// <summary>
        /// 将图片等比例拉伸后展示在框中
        /// </summary>
        /// <param name="img">要展示的图片</param>
        /// <param name="box">展示图片的框</param>
        public static void ShowImage(Image img, PictureBox box)
        {
            float widthRatio = (float)img.Width / box.Width;
            float heightRatio = (float)img.Height / box.Height;
            int newWidth, newHeight;
            if (widthRatio < heightRatio)
            {
                newWidth = (int)(img.Width / heightRatio);
                newHeight = box.Height;
            }
            else
            {
                newWidth = box.Width;
                newHeight = (int)(img.Height / widthRatio);
            }
            box.Image = img.GetThumbnailImage(newWidth, newHeight, () => false, IntPtr.Zero);
        }

        /// <summary>
        /// 求两个像素点RGB向量的距离
        /// </summary>
        /// <param name="p1">像素1</param>
        /// <param name="p2">像素2</param>
        /// <returns>距离</returns>
        public static int PixelDistance(Color p1, Color p2)
        {
            int R = p1.R - p2.R;
            int G = p1.G - p2.G;
            int B = p1.B - p2.B;
            return R * R + G * G + B * B;
        }

        /// <summary>
        /// 获取图片边缘的像素点
        /// </summary>
        /// <param name="img">图片</param>
        /// <param name="npixels">边缘像素点的数量</param>
        /// <returns>边缘像素点的数组</returns>
        public static unsafe Color[,] GetBorder(Bitmap img, out int npixels)
        {
            npixels = 0;
            Color[,] borderColors = new Color[img.Width, img.Height];
            BitmapData imgData = img.LockBits(new Rectangle(0, 0, img.Width, img.Height),
                ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            byte* imgRow = (byte*)imgData.Scan0.ToPointer();
            int bpp = 4;
            int stride = imgData.Stride;
            for (int y = 0; y < img.Height; y++)
            {
                int bi = 0, gi = 1, ri = 2, ai = 3;
                for (int x = 0; x < img.Width; x++)
                {
                    if (imgRow[ai] == 0)
                        borderColors[x, y] = Color.FromArgb(0);
                    else if ((x - 1 >= 0 && imgRow[ai - bpp] != 0) &&
                        (x + 1 < img.Width && imgRow[ai + bpp] != 0) &&
                        (y - 1 >= 0 && (imgRow - stride)[ai] != 0) &&
                        (y + 1 < img.Height && (imgRow + stride)[ai] != 0))
                        borderColors[x, y] = Color.FromArgb(0);
                    else
                    {
                        borderColors[x, y] = Color.FromArgb(imgRow[ai], imgRow[ri], imgRow[gi], imgRow[bi]);
                        npixels++;
                    }
                    ai += bpp;
                    bi += bpp;
                    gi += bpp;
                    ri += bpp;
                }
                imgRow += stride;
            }
            img.UnlockBits(imgData);
            return borderColors;
        }

        public static bool AlignImage(Color[,] baseColors, Color[,] borderColors,
            out int xAxis, out int yAxis, out long minDis,
            in int initStep, in int stepDivisor, in int extScale,
            ProgressBar bar, CancellationTokenSource cts,
            Form owner, Action<int, int, long> display)
        {
            int width = borderColors.GetLength(0);
            int height = borderColors.GetLength(1);
            minDis = (long)MaxPixelDis * width * height;
            xAxis = 0;
            yAxis = 0;
            int xRange = baseColors.GetLength(0) - width;
            int yRange = baseColors.GetLength(1) - height;
            int xStart = 0;
            int xEnd = xRange;
            int yStart = 0;
            int yEnd = yRange;
            int xStep = Math.Min((xEnd - xStart) / stepDivisor, initStep);
            int yStep = Math.Min((yEnd - yStart) / stepDivisor, initStep);
            bool xFlag = true;
            bool yFlag = true;
            if (xStep == 0)
                xStep = 1;
            if (yStep == 0)
                yStep = 1;
            while (xFlag || yFlag)
            {
                owner.Invoke(new Action(() =>
                {
                    bar.Minimum = xStart;
                    bar.Maximum = xEnd;
                }));

                if (!AlignImage(baseColors, borderColors,
                    xStart, xEnd, xStep,
                    yStart, yEnd, yStep,
                    ref minDis, ref xAxis, ref yAxis,
                    bar, cts, owner))
                    return false;

                if (display != null)
                    owner.Invoke(display, xAxis, yAxis, minDis);

                xStart = Math.Max(xAxis - xStep * extScale, 0);
                xEnd = Math.Min(xAxis + xStep * extScale, xRange);
                yStart = Math.Max(yAxis - yStep * extScale, 0);
                yEnd = Math.Min(yAxis + yStep * extScale, yRange);
                if (xStep == 1)
                    xFlag = false;
                if (xFlag)
                {
                    xStep = (xEnd - xStart) / stepDivisor;
                    if (xStep == 0)
                        xStep = 1;
                }
                if (yStep == 1)
                    yFlag = false;
                if (yFlag)
                {
                    yStep = (yEnd - yStart) / stepDivisor;
                    if (yStep == 0)
                        yStep = 1;
                }
            }
            return true;
        }

        public static bool AlignImage(in Color[,] baseColors, in Color[,] borderColors,
            in int xStart, in int xEnd, in int xStep,
            in int yStart, in int yEnd, in int yStep,
            ref long minDis, ref int xAxis, ref int yAxis,
            ProgressBar bar, in CancellationTokenSource cts, Form owner)
        {
            int width = borderColors.GetLength(0);
            int height = borderColors.GetLength(1);
            for (int i = xStart; i <= xEnd; i += xStep)
            {
                owner.Invoke(new Action(() => bar.Value = i));
                for (int j = yStart; j <= yEnd; j += yStep)
                {
                    if (cts.IsCancellationRequested)
                        return false;
                    long dis = 0;
                    for (int x = 0; x < width; x++)
                    {
                        for (int y = 0; y < height; y++)
                            if (borderColors[x, y].A != 0)
                                dis += PixelDistance(baseColors[i + x, j + y], borderColors[x, y]);
                        if (dis >= minDis)
                            break;
                    }
                    if (dis < minDis)
                    {
                        minDis = dis;
                        xAxis = i;
                        yAxis = j;
                    }
                }
            }
            return true;
        }

        public static unsafe bool IsTransparent(in Bitmap img,
            out Dictionary<Color, int> numOfColor)
        {
            numOfColor = new Dictionary<Color, int>();
            BitmapData imgData = img.LockBits(new Rectangle(0, 0,
                img.Width, img.Height),
                ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            byte* row = (byte*)imgData.Scan0.ToPointer();
            int bpp = 4;
            int stride = imgData.Stride;
            for (int y = 0; y < img.Height; y++)
            {
                int bi = 0, gi = 1, ri = 2, ai = 3;
                for (int x = 0; x < img.Width; x++)
                {
                    Color color = Color.FromArgb(row[ai], row[ri], row[gi], row[bi]);
                    if (color.A == 0)
                    {
                        img.UnlockBits(imgData);
                        return true;
                    }
                    if (!numOfColor.ContainsKey(color))
                        numOfColor.Add(color, 1);
                    else
                        numOfColor[color]++;
                    ai += bpp;
                    bi += bpp;
                    gi += bpp;
                    ri += bpp;
                }
                row += stride;
            }
            img.UnlockBits(imgData);
            return false;
        }

        public static unsafe Dictionary<Color, int> CountColors(in Bitmap img)
        {
            Dictionary<Color, int> numOfColor = new Dictionary<Color, int>();
            BitmapData imgData = img.LockBits(new Rectangle(0, 0,
                img.Width, img.Height),
                ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            byte* row = (byte*)imgData.Scan0.ToPointer();
            int bpp = 4;
            int stride = imgData.Stride;
            for (int y = 0; y < img.Height; y++)
            {
                int bi = 0, gi = 1, ri = 2, ai = 3;
                for (int x = 0; x < img.Width; x++)
                {
                    Color color = Color.FromArgb(row[ai], row[ri], row[gi], row[bi]);
                    if (!numOfColor.ContainsKey(color))
                        numOfColor.Add(color, 1);
                    else
                        numOfColor[color]++;
                    ai += bpp;
                    bi += bpp;
                    gi += bpp;
                    ri += bpp;
                }
                row += stride;
            }
            img.UnlockBits(imgData);
            return numOfColor;
        }

        public static unsafe void ClearColor(ref Bitmap img, Color color, int distance)
        {
            if (img.PixelFormat != PixelFormat.Format32bppArgb)
                img = img.Clone(new Rectangle(0, 0, img.Width, img.Height),
                    PixelFormat.Format32bppArgb);
            BitmapData imgData = img.LockBits(new Rectangle(0, 0, img.Width, img.Height),
                ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
            byte* row = (byte*)imgData.Scan0.ToPointer();
            int bpp = 4;
            int stride = imgData.Stride;
            for (int y = 0; y < img.Height; y++)
            {
                int bi = 0, gi = 1, ri = 2, ai = 3;
                for (int x = 0; x < img.Width; x++)
                {
                    int a = row[ai], r = row[ri], b = row[bi], g = row[gi];
                    if (r * r + b * b + g * g < distance)
                    {
                        row[ri] = row[gi] = row[bi] = row[ai] = 0;
                    }
                    ai += bpp;
                    bi += bpp;
                    gi += bpp;
                    ri += bpp;
                }
                row += stride;
            }
            img.UnlockBits(imgData);
        }

        public static unsafe Bitmap LatticeImage(in int width, in int height)
        {
            Bitmap bg = new Bitmap(width, height);
            BitmapData bgData = bg.LockBits(new Rectangle(0, 0, width, height),
                ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            byte* row = (byte*)bgData.Scan0.ToPointer();
            int bpp = 3;
            int stride = bgData.Stride;
            for (int y = 0; y < height; y++)
            {
                int bi = 0, gi = 1, ri = 2;
                for (int x = 0; x < width; x++)
                {
                    if ((x / 10 + y / 10) % 2 == 0)
                        row[ri] = row[gi] = row[bi] = 255;
                    else
                        row[ri] = row[gi] = row[bi] = 211;
                    bi += bpp;
                    gi += bpp;
                    ri += bpp;
                }
                row += stride;
            }
            bg.UnlockBits(bgData);
            return bg;
        }

        public static unsafe Color[,] BitmapToColors(Bitmap img)
        {
            Color[,] imgColors = new Color[img.Width, img.Height];
            BitmapData imgData = img.LockBits(new Rectangle(0, 0, img.Width, img.Height),
                ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            byte* imgRow = (byte*)imgData.Scan0.ToPointer();
            int bpp = 4;
            int stride = imgData.Stride;
            for (int y = 0; y < img.Height; y++)
            {
                int bi = 0, gi = 1, ri = 2, ai = 3;
                for (int x = 0; x < img.Width; x++)
                {
                    imgColors[x, y] = Color.FromArgb(imgRow[ai], imgRow[ri], imgRow[gi], imgRow[bi]);
                    ai += bpp;
                    bi += bpp;
                    gi += bpp;
                    ri += bpp;
                }
                imgRow += stride;
            }
            img.UnlockBits(imgData);
            return imgColors;
        }

        public static long ImageDistance(Color[,] img1, Color[,] img2, int x, int y)
        {
            int width = img2.GetLength(0);
            int height = img2.GetLength(1);
            long dis = 0;
            for (int i = 0; i < width; i++)
                for (int j = 0; j < height; j++)
                    if (img2[i, j].A != 0)
                        dis += PixelDistance(img1[x + i, y + j], img2[i, j]);
            return dis;
        }

        public static double GetFit(long distance, int npixels)
        {
            return (1 - Math.Sqrt((double)distance / npixels / MaxPixelDis)) * 100;
        }

        // ════════════════════════════════════════════════════════════════════
        // ── F图横向分割：边缘列像素重复检测 ──────────────────────────────
        // ════════════════════════════════════════════════════════════════════

        /// <summary>
        /// 检测F图（差分横图）的分割线位置。
        /// 原理：取第一列和/或最后一列像素作为参考，逐列比较像素相似度，
        ///       当某列与参考列足够相似时，认为是两帧之间的分割边界。
        /// </summary>
        /// <param name="sheet">差分横图</param>
        /// <param name="threshold">颜色相似度阈值（每通道平均差值，越小越严格）</param>
        /// <param name="minWidth">两个分割点之间的最小宽度（防止误检）</param>
        /// <param name="edgeSide">0=首列+尾列, 1=仅首列, 2=仅尾列</param>
        /// <returns>分割点X坐标列表，首元素为0，末元素为图宽</returns>
        public static unsafe List<int> DetectSpriteSheetCuts(
            Bitmap sheet, float threshold, int minWidth, int edgeSide)
        {
            int w = sheet.Width, h = sheet.Height;
            BitmapData data = sheet.LockBits(
                new Rectangle(0, 0, w, h),
                ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            byte* ptr = (byte*)data.Scan0.ToPointer();
            int stride = data.Stride;

            // 读取参考列
            float[] firstCol = new float[h * 3];
            float[] lastCol  = new float[h * 3];
            for (int y = 0; y < h; y++)
            {
                byte* row = ptr + y * stride;
                // 第一列
                firstCol[y*3+0] = row[2]; // R
                firstCol[y*3+1] = row[1]; // G
                firstCol[y*3+2] = row[0]; // B
                // 最后一列
                byte* lastPx = row + (w-1)*4;
                lastCol[y*3+0] = lastPx[2];
                lastCol[y*3+1] = lastPx[1];
                lastCol[y*3+2] = lastPx[0];
            }

            List<int> cuts = new List<int> { 0 };

            for (int x = 1; x < w; x++)
            {
                if (x - cuts[cuts.Count - 1] < minWidth) continue;

                // 计算当前列与参考列的平均颜色差
                float diffFirst = 0f, diffLast = 0f;
                for (int y = 0; y < h; y++)
                {
                    byte* row = ptr + y * stride + x * 4;
                    float r = row[2], g = row[1], b = row[0];
                    diffFirst += (Math.Abs(r - firstCol[y*3+0]) +
                                  Math.Abs(g - firstCol[y*3+1]) +
                                  Math.Abs(b - firstCol[y*3+2])) / 3f;
                    diffLast  += (Math.Abs(r - lastCol[y*3+0]) +
                                  Math.Abs(g - lastCol[y*3+1]) +
                                  Math.Abs(b - lastCol[y*3+2])) / 3f;
                }
                diffFirst /= h;
                diffLast  /= h;

                bool isRepeat = edgeSide == 0 ? (diffFirst < threshold || diffLast < threshold)
                              : edgeSide == 1 ? diffFirst < threshold
                                              : diffLast  < threshold;
                if (isRepeat)
                    cuts.Add(x);
            }

            cuts.Add(w);
            sheet.UnlockBits(data);
            return cuts;
        }

        /// <summary>
        /// 按分割点列表裁剪F图，返回各帧 Bitmap 列表。
        /// </summary>
        public static List<Bitmap> SplitSpriteSheet(Bitmap sheet, List<int> cuts)
        {
            var result = new List<Bitmap>();
            for (int i = 0; i < cuts.Count - 1; i++)
            {
                int x0 = cuts[i], x1 = cuts[i + 1];
                Rectangle rect = new Rectangle(x0, 0, x1 - x0, sheet.Height);
                Bitmap tile = sheet.Clone(rect, sheet.PixelFormat);
                if (tile.PixelFormat != PixelFormat.Format32bppArgb)
                    tile = tile.Clone(new Rectangle(0, 0, tile.Width, tile.Height),
                        PixelFormat.Format32bppArgb);
                result.Add(tile);
            }
            return result;
        }

        // ════════════════════════════════════════════════════════════════════
        // ── 立绘透明通道掩码去背 ────────────────────────────────────────
        // ════════════════════════════════════════════════════════════════════

        /// <summary>
        /// 以立绘的透明通道为掩码，清除差分图中对应透明区域的杂色像素。
        /// 改进点：
        ///   1. alphaThreshold：立绘像素 alpha 低于此值即视为透明，去除差分对应像素
        ///   2. featherRadius：对掩码做高斯模糊，使合成边缘更自然
        /// </summary>
        /// <param name="tile">差分图（单帧）</param>
        /// <param name="portrait">立绘图（有透明通道）</param>
        /// <param name="offsetX">差分在立绘上的 X 偏移</param>
        /// <param name="offsetY">差分在立绘上的 Y 偏移</param>
        /// <param name="alphaThreshold">alpha 低于此值视为透明（0~254）</param>
        /// <param name="featherRadius">羽化半径（0=不羽化）</param>
        /// <returns>处理后的差分 Bitmap</returns>
        public static unsafe Bitmap ApplyAlphaMask(
            Bitmap tile, Bitmap portrait,
            int offsetX, int offsetY,
            int alphaThreshold, int featherRadius)
        {
            int tw = tile.Width, th = tile.Height;
            int pw = portrait.Width, ph = portrait.Height;

            // 1. 构建浮点掩码 [0,1]，基于立绘 alpha
            float[] mask = new float[tw * th];

            BitmapData portData = portrait.LockBits(
                new Rectangle(0, 0, pw, ph),
                ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            byte* pPtr = (byte*)portData.Scan0.ToPointer();
            int pStride = portData.Stride;

            for (int ty = 0; ty < th; ty++)
            {
                for (int tx = 0; tx < tw; tx++)
                {
                    int px = offsetX + tx, py = offsetY + ty;
                    if (px < 0 || py < 0 || px >= pw || py >= ph)
                    {
                        mask[ty * tw + tx] = 0f;
                        continue;
                    }
                    int pAlpha = pPtr[py * pStride + px * 4 + 3];
                    mask[ty * tw + tx] = pAlpha <= alphaThreshold ? 0f
                        : (float)(pAlpha - alphaThreshold) / (255 - alphaThreshold);
                }
            }
            portrait.UnlockBits(portData);

            // 2. 高斯羽化
            if (featherRadius > 0)
                mask = GaussianBlur(mask, tw, th, featherRadius);

            // 3. 应用掩码到差分图
            if (tile.PixelFormat != PixelFormat.Format32bppArgb)
                tile = tile.Clone(new Rectangle(0, 0, tw, th), PixelFormat.Format32bppArgb);

            BitmapData tileData = tile.LockBits(
                new Rectangle(0, 0, tw, th),
                ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
            byte* tPtr = (byte*)tileData.Scan0.ToPointer();
            int tStride = tileData.Stride;

            for (int ty = 0; ty < th; ty++)
            {
                for (int tx = 0; tx < tw; tx++)
                {
                    int idx = ty * tStride + tx * 4;
                    float origA = tPtr[idx + 3] / 255f;
                    tPtr[idx + 3] = (byte)Math.Round(origA * mask[ty * tw + tx] * 255f);
                }
            }
            tile.UnlockBits(tileData);
            return tile;
        }

        /// <summary>
        /// 对浮点掩码做两次一维高斯模糊（先水平后垂直）。
        /// </summary>
        private static float[] GaussianBlur(float[] src, int w, int h, int radius)
        {
            float sigma = radius / 2f;
            int ksize = radius * 2 + 1;
            float[] kernel = new float[ksize];
            float ksum = 0f;
            for (int i = 0; i < ksize; i++)
            {
                float x = i - radius;
                kernel[i] = (float)Math.Exp(-(x * x) / (2 * sigma * sigma));
                ksum += kernel[i];
            }
            for (int i = 0; i < ksize; i++) kernel[i] /= ksum;

            float[] tmp = new float[w * h];
            float[] dst = new float[w * h];

            // 水平
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float s = 0f;
                    for (int k = 0; k < ksize; k++)
                    {
                        int sx = x + k - radius;
                        if (sx < 0) sx = 0;
                        if (sx >= w) sx = w - 1;
                        s += src[y * w + sx] * kernel[k];
                    }
                    tmp[y * w + x] = s;
                }

            // 垂直
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float s = 0f;
                    for (int k = 0; k < ksize; k++)
                    {
                        int sy = y + k - radius;
                        if (sy < 0) sy = 0;
                        if (sy >= h) sy = h - 1;
                        s += tmp[sy * w + x] * kernel[k];
                    }
                    dst[y * w + x] = s;
                }

            return dst;
        }
    }
}
