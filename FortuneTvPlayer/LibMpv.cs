using System.Runtime.InteropServices;
using System.Text;

namespace FortuneTvPlayer;

internal static class LibMpv
{
    private const string DllName = "libmpv-2.dll";

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern nint mpv_create();

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int mpv_initialize(nint ctx);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void mpv_terminate_destroy(nint ctx);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    private static extern int mpv_set_option_string(nint ctx, string name, string value);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    private static extern int mpv_command(nint ctx, nint args);

    internal static void SetOptionString(nint ctx, string name, string value)
    {
        if (mpv_set_option_string(ctx, name, value) < 0)
        {
            throw new InvalidOperationException($"mpv option failed: {name}={value}");
        }
    }

    internal static void Command(nint ctx, params string[] command)
    {
        var allocations = new List<nint>();

        try
        {
            allocations.AddRange(command.Select(AllocUtf8));
            allocations.Add(nint.Zero);

            var argv = Marshal.AllocHGlobal(IntPtr.Size * allocations.Count);
            try
            {
                for (var i = 0; i < allocations.Count; i++)
                {
                    Marshal.WriteIntPtr(argv, i * IntPtr.Size, allocations[i]);
                }

                if (mpv_command(ctx, argv) < 0)
                {
                    throw new InvalidOperationException($"mpv command failed: {string.Join(" ", command)}");
                }
            }
            finally
            {
                Marshal.FreeHGlobal(argv);
            }
        }
        finally
        {
            foreach (var ptr in allocations.Where(ptr => ptr != nint.Zero))
            {
                Marshal.FreeHGlobal(ptr);
            }
        }
    }

    private static nint AllocUtf8(string value)
    {
        var bytes = Encoding.UTF8.GetBytes(value + "\0");
        var ptr = Marshal.AllocHGlobal(bytes.Length);
        Marshal.Copy(bytes, 0, ptr, bytes.Length);
        return ptr;
    }
}
