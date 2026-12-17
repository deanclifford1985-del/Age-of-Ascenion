#if CROWNMERE_ACCEPTANCE && UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System;
using System.Collections;
using System.Diagnostics;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Ascension
{
    // For a disposable player only. Screen.SetResolution can clamp a window to
    // its monitor. Resize only this test process's own client area, without
    // changing display mode, keyboard focus, position or stacking order.
    internal static class HudResolution
    {
        [StructLayout(LayoutKind.Sequential)] struct Box { public int x,y,right,bottom; }
        [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr handle, out Box rect);
        [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr handle,out Box rect);
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr handle,out uint id);
        [DllImport("user32.dll")] static extern IntPtr GetActiveWindow();
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr window,IntPtr after,int x,int y,int width,int height,uint flags);

        internal static IEnumerator Apply(int width,int height)
        {
            Screen.SetResolution(width,height,FullScreenMode.Windowed);
            var end=new WaitForEndOfFrame();
            for (int i=0;i<15;i++)yield return end;
            if (Screen.width!=width || Screen.height!=height)
            {
                using var process=Process.GetCurrentProcess();
                IntPtr window=process.MainWindowHandle;
                if (window==IntPtr.Zero) window=GetActiveWindow();
                if (window==IntPtr.Zero || GetWindowThreadProcessId(window,out uint id)==0 || id!=process.Id ||
                    !GetClientRect(window,out var client) || !GetWindowRect(window,out var outer))
                    throw new InvalidOperationException("Cannot identify test window");
                int w=width+outer.right-outer.x-(client.right-client.x);
                int h=height+outer.bottom-outer.y-(client.bottom-client.y);
                if (!SetWindowPos(window,IntPtr.Zero,0,0,w,h,0x16))throw new InvalidOperationException("Client size");
                for(int i=0;i<24;++i)yield return end;
            }
            if(Screen.width!=width || Screen.height!=height)
                throw new InvalidOperationException($"Expected {width}x{height}, received {Screen.width}x{Screen.height}");
        }
    }
}
#endif
