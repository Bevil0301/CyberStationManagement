using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CyberStationManagement.Utils
{
    /// <summary>
    /// Helper xử lý ảnh sản phẩm.
    /// Ảnh được lưu trong thư mục ProductImages/ bên cạnh exe.
    /// </summary>
    public static class ImageHelper
    {
        // Thư mục lưu ảnh sản phẩm (tạo tự động nếu chưa có)
        public static string ProductImageFolder
        {
            get
            {
                string folder = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "ProductImages");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);
                return folder;
            }
        }

        /// <summary>
        /// Load ảnh sản phẩm. Nếu không tìm thấy → trả về ảnh mặc định.
        /// </summary>
        public static Image LoadProductImage(string imagePath, int width = 80, int height = 80)
        {
            try
            {
                if (!string.IsNullOrEmpty(imagePath))
                {
                    // Thử absolute path trước
                    string fullPath = imagePath;
                    if (!Path.IsPathRooted(imagePath))
                        fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, imagePath);

                    if (File.Exists(fullPath))
                    {
                        using (var orig = Image.FromFile(fullPath))
                            return ResizeImage(orig, width, height);
                    }
                }
            }
            catch { /* fall through */ }

            return CreateDefaultProductImage(width, height);
        }

        /// <summary>
        /// Copy ảnh từ source vào thư mục ProductImages, trả về relative path.
        /// </summary>
        public static string SaveProductImage(string sourcePath, string productCode)
        {
            if (string.IsNullOrEmpty(sourcePath) || !File.Exists(sourcePath))
                return null;

            string ext = Path.GetExtension(sourcePath).ToLower();
            string fileName = $"{productCode}{ext}";
            string destPath = Path.Combine(ProductImageFolder, fileName);

            File.Copy(sourcePath, destPath, overwrite: true);

            // Trả về relative path
            return Path.Combine("ProductImages", fileName);
        }

        /// <summary>
        /// Tạo ảnh placeholder màu xám với icon hộp.
        /// </summary>
        public static Image CreateDefaultProductImage(int width = 80, int height = 80)
        {
            var bmp = new Bitmap(width, height);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(230, 232, 236));

                // Icon hộp đơn giản
                using (var pen = new Pen(Color.FromArgb(180, 185, 195), 2))
                {
                    int mx = width / 2, my = height / 2;
                    int bw = width * 2 / 5, bh = height * 2 / 5;

                    // Thân hộp
                    g.DrawRectangle(pen, mx - bw / 2, my - bh / 2 + 4, bw, bh);
                    // Nắp hộp
                    g.DrawLine(pen, mx - bw / 2, my - bh / 2 + 4, mx - bw / 4, my - bh / 2 - 4);
                    g.DrawLine(pen, mx - bw / 4, my - bh / 2 - 4, mx + bw / 4, my - bh / 2 - 4);
                    g.DrawLine(pen, mx + bw / 4, my - bh / 2 - 4, mx + bw / 2, my - bh / 2 + 4);
                }

                // Text "No Image"
                using (var font = new Font("Segoe UI", Math.Max(6f, width / 12f)))
                using (var brush = new SolidBrush(Color.FromArgb(150, 155, 165)))
                {
                    var sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Far
                    };
                    g.DrawString("No Image", font, brush,
                        new RectangleF(0, 0, width, height - 4), sf);
                }
            }
            return bmp;
        }

        private static Image ResizeImage(Image source, int width, int height)
        {
            var bmp = new Bitmap(width, height);
            using (var g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

                // Maintain aspect ratio với letterbox
                float ratioX = (float)width / source.Width;
                float ratioY = (float)height / source.Height;
                float ratio = Math.Min(ratioX, ratioY);
                int newW = (int)(source.Width * ratio);
                int newH = (int)(source.Height * ratio);
                int offX = (width - newW) / 2;
                int offY = (height - newH) / 2;

                g.Clear(Color.FromArgb(245, 245, 245));
                g.DrawImage(source, offX, offY, newW, newH);
            }
            return bmp;
        }

        /// <summary>
        /// Mở dialog chọn file ảnh, trả về path được chọn (hoặc null nếu cancel).
        /// </summary>
        public static string BrowseImageFile()
        {
            using (var dlg = new OpenFileDialog
            {
                Title = "Chon anh san pham",
                Filter = "Image files (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All files (*.*)|*.*",
                FilterIndex = 1
            })
            {
                return dlg.ShowDialog() == DialogResult.OK ? dlg.FileName : null;
            }
        }
    }
}