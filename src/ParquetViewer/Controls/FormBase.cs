using ParquetViewer.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ParquetViewer.Controls
{
    public class FormBase : Form
    {
        private static List<FormBase> _openForms = new();
        public static IEnumerable<FormBase> OpenForms => _openForms.Where(form => form?.IsDisposed == false);

        protected FormBase()
        {
            this.Load += (object? _, EventArgs _) =>
            {
                _openForms.Add(this);
                SetTheme(AppSettings.GetTheme());
            };
        }

        public virtual void SetTheme(Theme theme)
        {
            if (DesignMode)
            {
                return;
            }

            if (theme == Theme.LightModeTheme)
            {
                this.UseLightModeTitleBar();
            }
            else
            {
                this.UseDarkModeTitleBar();
            }

            this.BackColor = theme.FormBackgroundColor;
            this.ForeColor = theme.TextColor;
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        private const int DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1 = 19;
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

        private const uint WM_NCACTIVATE = 0x0086;

        private void UseDarkModeTitleBar() => UseImmersiveDarkMode(this.Handle, true);
        private void UseLightModeTitleBar() => UseImmersiveDarkMode(this.Handle, false);

        // Source: https://stackoverflow.com/a/62811758/1458738
        private static bool UseImmersiveDarkMode(IntPtr handle, bool enabled)
        {
            if (IsWindows10OrGreater(17763))
            {
                var attribute = DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1;
                if (IsWindows10OrGreater(18985))
                {
                    attribute = DWMWA_USE_IMMERSIVE_DARK_MODE;
                }

                int useImmersiveDarkMode = enabled ? 1 : 0;
                bool isSuccess = DwmSetWindowAttribute(handle, (int)attribute, ref useImmersiveDarkMode, sizeof(int)) == 0;
                if (isSuccess)
                {
                    // DWM 修改深色标题栏属性后不会主动重绘非客户区，通过切换一次非客户区激活状态强制标题栏重绘，否则要等最大化/还原才刷新
                    IntPtr activeState = Form.ActiveForm?.Handle == handle ? (IntPtr)1 : IntPtr.Zero;
                    IntPtr inactiveState = activeState == IntPtr.Zero ? (IntPtr)1 : IntPtr.Zero;
                    SendMessage(handle, WM_NCACTIVATE, inactiveState, (IntPtr)(-1));
                    SendMessage(handle, WM_NCACTIVATE, activeState, (IntPtr)(-1));
                }

                return isSuccess;
            }

            return false;
        }

        private static bool IsWindows10OrGreater(int build = -1)
        {
            return Environment.OSVersion.Version.Major >= 10 && Environment.OSVersion.Version.Build >= build;
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            _openForms.Remove(this);
        }
    }
}