using ParquetViewer.Controls;
using ParquetViewer.Helpers;
using System.Drawing;
using System.Windows.Forms;

namespace ParquetViewer
{
    public partial class MainForm
    {
        public override void SetTheme(Theme theme)
        {
            if (DesignMode)
            {
                return;
            }

            base.SetTheme(theme);
            this.mainGridView.GridTheme = theme;
            this.mainMenuStrip.BackColor = theme.FormBackgroundColor;
            this.mainMenuStrip.ForeColor = theme.TextColor;
            foreach (ToolStripItem item in mainMenuStrip.Children())
            {
                //HACK: Small hack to determine if we're in light mode and should use the default paint event
                var shouldUseDefaultSeparatorPaintEvent = !theme.HasToolStripRendererProvider;
                if (item is ThemableToolStripSeperator separator)
                {
                    separator.BackColor = shouldUseDefaultSeparatorPaintEvent ? Color.Transparent /*disable custom paint event*/ : theme.FormBackgroundColor;
                }

                item.BackColor = theme.FormBackgroundColor;
                item.ForeColor = theme.TextColor;
            }
            this.mainStatusStrip.BackColor = theme.FormBackgroundColor;
            this.mainStatusStrip.ForeColor = theme.TextColor;
            this.mainGridView.BorderStyle = BorderStyle.Fixed3D;
            this.searchFilterLabel.LinkColor = theme.HyperlinkColor;
            this.searchFilterLabel.ActiveLinkColor = theme.ActiveHyperlinkColor;

            // 工具栏按钮统一应用主题色，避免深色模式下出现黑字/白底等不可读组合
            // 关闭视觉样式背景色，使 ForeColor/BackColor 在深浅主题下都生效
            this.runQueryButton.UseVisualStyleBackColor = false;
            this.runQueryButton.BackColor = theme.FormBackgroundColor;
            this.runQueryButton.ForeColor = theme.TextColor;
            this.clearFilterButton.UseVisualStyleBackColor = false;
            this.clearFilterButton.BackColor = theme.FormBackgroundColor;
            this.clearFilterButton.ForeColor = theme.TextColor;

            this.previousOffsetButton.UseVisualStyleBackColor = false;
            this.previousOffsetButton.BackColor = theme.FormBackgroundColor;
            this.previousOffsetButton.ForeColor = theme.TextColor;
            this.previousOffsetButton.DisabledForeColor = theme.TextColor;
            this.nextOffsetButton.UseVisualStyleBackColor = false;
            this.nextOffsetButton.BackColor = theme.FormBackgroundColor;
            this.nextOffsetButton.ForeColor = theme.TextColor;
            this.nextOffsetButton.DisabledForeColor = theme.TextColor;
            this.loadAllRowsButton.UseVisualStyleBackColor = false;
            this.loadAllRowsButton.BackColor = theme.FormBackgroundColor;
            this.loadAllRowsButton.ForeColor = theme.TextColor;
            this.loadAllRowsButton.DisabledForeColor = theme.TextColor;

            this.mainMenuStrip.Renderer = theme.ToolStripRenderer;
        }
    }
}