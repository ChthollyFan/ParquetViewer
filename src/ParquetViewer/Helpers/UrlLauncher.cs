using System;
using System.Diagnostics;
using System.Security.Principal;

namespace ParquetViewer.Helpers
{
    /// <summary>
    /// 用系统默认浏览器打开外部链接。
    /// 以提升（管理员）权限运行时直接 ShellExecute 会让浏览器继承提升权限；若用户此时已有一个
    /// 普通权限运行的浏览器实例，Edge 等浏览器会弹出「现有实例正在以提升的权限运行」并重启/关闭
    /// 已有实例。因此提升权限下改为经普通权限的桌面外壳（explorer.exe）转交打开。
    /// </summary>
    public static class UrlLauncher
    {
        public const string ExplorerExecutableName = "explorer.exe";

        /**
         * @brief 判断当前进程是否以管理员（提升）权限运行
         * @return 以提升权限运行时返回 true
         */
        public static bool IsCurrentProcessElevated()
        {
            using WindowsIdentity identity = WindowsIdentity.GetCurrent();
            WindowsPrincipal principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }

        /**
         * @brief 判断打开链接前是否需要交给桌面外壳（explorer.exe）转交
         * @param isProcessElevated 当前进程是否以提升权限运行
         * @return 需要转交时返回 true
         * @note 普通权限进程走标准 ShellExecute 即可，不需要转交
         */
        public static bool ShouldOpenViaShell(bool isProcessElevated)
        {
            return isProcessElevated;
        }

        /**
         * @brief 生成打开指定链接所需的进程启动信息
         * @param url 要打开的链接
         * @param isProcessElevated 当前进程是否以提升权限运行
         * @return 提升权限时经 explorer.exe 转交，否则走标准 ShellExecute
         */
        public static ProcessStartInfo CreateStartInfo(Uri url, bool isProcessElevated)
        {
            if (url is null)
            {
                throw new ArgumentNullException(nameof(url));
            }

            if (ShouldOpenViaShell(isProcessElevated))
            {
                //explorer.exe 会把链接转交给已以普通权限运行的桌面外壳，由它以普通权限打开默认浏览器
                return new ProcessStartInfo(ExplorerExecutableName, $"\"{url}\"")
                {
                    UseShellExecute = false
                };
            }

            return new ProcessStartInfo(url.ToString())
            {
                UseShellExecute = true
            };
        }

        /**
         * @brief 用系统默认浏览器打开指定链接
         * @param url 要打开的链接
         */
        public static void Open(Uri url)
        {
            Open(url, IsCurrentProcessElevated());
        }

        /**
         * @brief 用系统默认浏览器打开指定链接
         * @param url 要打开的链接
         * @param isProcessElevated 当前进程是否以提升权限运行
         * @note 经 explorer.exe 转交失败时退回标准 ShellExecute，避免链接完全打不开
         */
        public static void Open(Uri url, bool isProcessElevated)
        {
            try
            {
                Process.Start(CreateStartInfo(url, isProcessElevated));
            }
            catch when (ShouldOpenViaShell(isProcessElevated))
            {
                Process.Start(new ProcessStartInfo(url.ToString()) { UseShellExecute = true });
            }
        }
    }
}