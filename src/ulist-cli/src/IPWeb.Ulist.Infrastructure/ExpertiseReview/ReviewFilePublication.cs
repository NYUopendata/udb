using System.ComponentModel;
using System.Runtime.InteropServices;
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

internal static class ReviewFilePublication
{
    // The completed temporary file is in the destination directory. A link installs
    // its inode atomically and fails if the destination exists; it never replaces it.
    // File.Move(..., false) is insufficient for concurrent Unix publishers.
    internal static void PublishNew(string temporary,string destination)
    {
        if(OperatingSystem.IsWindows()){File.Move(temporary,destination,false);return;}
        if(Link(temporary,destination)!=0)
            throw new IOException("ExpertiseReview.AtomicPublishFailed",new Win32Exception(Marshal.GetLastPInvokeError()));
    }
    [DllImport("libc",EntryPoint="link",SetLastError=true)]
    private static extern int Link([MarshalAs(UnmanagedType.LPUTF8Str)] string existing,[MarshalAs(UnmanagedType.LPUTF8Str)] string destination);
}
