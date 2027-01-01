using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Win32.OpenGl;
using Xunit;

namespace Avalonia.IntegrationTests.Win32;

public class WglGdiResourceManagerTests
{
    [Fact]
    public async Task Concurrent_Operations_Do_Not_Deadlock()
    {
        var tasks = Enumerable.Range(0, 4).Select(_ => Task.Run(() =>
        {
            for (var i = 0; i < 200; i++)
            {
                var hwnd = WglGdiResourceManager.CreateOffscreenWindow();
                Assert.NotEqual(IntPtr.Zero, hwnd);

                var dc = WglGdiResourceManager.GetDC(hwnd);
                Assert.NotEqual(IntPtr.Zero, dc);

                WglGdiResourceManager.ReleaseDC(hwnd, dc);
                WglGdiResourceManager.DestroyWindow(hwnd);
            }
        })).ToArray();

        await Task.WhenAll(tasks).WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
    }
}
