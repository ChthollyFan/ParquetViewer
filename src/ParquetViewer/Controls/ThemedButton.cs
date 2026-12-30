using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ParquetViewer.Controls
{
    /// <summary>
    /// 支持禁用态文字自定义颜色的按钮。
    /// .NET 10 WinForms 的 Button 禁用时会忽略 ForeColor 把文字画成近黑色，
    /// 深色主题下不可读，因此禁用态在这里自行绘制背景、图标和文本。
    /// </summary>
    public class ThemedButton : Button
    {
        private const int ImageTextGap = 4;

        /// <summary>
        /// 禁用态文字颜色；Color.Empty 时回退到系统默认绘制。
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color DisabledForeColor { get; set; } = Color.Empty;

        protected override void OnPaint(PaintEventArgs pevent)
        {
            if (Enabled || DisabledForeColor.IsEmpty)
            {
                base.OnPaint(pevent);
                return;
            }

            Graphics graphics = pevent.Graphics;
            using (SolidBrush backBrush = new SolidBrush(BackColor))
            {
                graphics.FillRectangle(backBrush, ClientRectangle);
            }

            Image? image = Image;
            bool hasImage = image is not null;
            bool hasText = !string.IsNullOrEmpty(Text);
            if (!hasImage && !hasText)
            {
                return;
            }

            // 与原 Button 的 ImageBeforeText 布局保持一致：图标在左、文字在右，整体水平居中
            Rectangle contentRect = new Rectangle(
                Padding.Left,
                Padding.Top,
                ClientRectangle.Width - Padding.Horizontal,
                ClientRectangle.Height - Padding.Vertical);

            int textWidth = hasText
                ? TextRenderer.MeasureText(
                    graphics, Text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.SingleLine).Width
                : 0;
            int imageWidth = hasImage ? image!.Width : 0;
            int gap = hasImage && hasText ? ImageTextGap : 0;
            int totalWidth = Math.Min(imageWidth + gap + textWidth, contentRect.Width);
            int startX = contentRect.Left + Math.Max(0, (contentRect.Width - totalWidth) / 2);

            if (hasImage)
            {
                int imageY = contentRect.Top + Math.Max(0, (contentRect.Height - image!.Height) / 2);
                graphics.DrawImage(image, new Rectangle(startX, imageY, image.Width, image.Height));
                startX += image.Width + gap;
            }

            if (hasText)
            {
                Rectangle textRect = new Rectangle(
                    startX, contentRect.Top, Math.Max(0, contentRect.Right - startX), contentRect.Height);
                TextRenderer.DrawText(
                    graphics,
                    Text,
                    Font,
                    textRect,
                    DisabledForeColor,
                    TextFormatFlags.VerticalCenter
                        | TextFormatFlags.Left
                        | TextFormatFlags.SingleLine
                        | TextFormatFlags.EndEllipsis);
            }
        }
    }
}
