using System.Runtime.InteropServices;
using System.Text;

namespace HoursAgent;

/// <summary>
/// Medatech UK CredMan username (same target resolution as Priority Agent). Password is never logged.
/// </summary>
public static class PriorityAgentCredMan
{
    public const string TargetEnv = "PRIORITY_AGENT_MEDATECH_CREDMAN_TARGET";
    public const string TestUsernameEnv = "PRIORITY_AGENT_TEST_CREDMAN_USERNAME";
    public const string TestPasswordEnv = "PRIORITY_AGENT_TEST_MEDATECH_PASSWORD";
    public const string DefaultTarget = "CE/Priority/Medatech";

    public static string ResolveTarget()
    {
        string? raw = Environment.GetEnvironmentVariable(TargetEnv);
        if (!string.IsNullOrWhiteSpace(raw))
            return raw.Trim();
        return DefaultTarget;
    }

    public const string TestSinkEnv = "PRIORITY_AGENT_TEST_CREDMAN_SINK";

    public static bool HasPassword(string? target = null)
    {
        return TryReadPasswordBlob(target, out string? password) && !string.IsNullOrEmpty(password);
    }

    public static string? ReadPassword(string? target = null)
    {
        return TryReadPasswordBlob(target, out string? password) ? password : null;
    }

    public static bool Write(string username, string password, string? target = null)
    {
        username = (username ?? "").Trim();
        if (username.Length == 0 || string.IsNullOrEmpty(password))
            return false;
        target ??= ResolveTarget();
        string? sink = Environment.GetEnvironmentVariable(TestSinkEnv);
        if (!string.IsNullOrWhiteSpace(sink))
        {
            string? dir = Path.GetDirectoryName(sink);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);
            File.WriteAllText(sink, username);
            return true;
        }
        if (!OperatingSystem.IsWindows())
            return false;
        byte[] blob = Encoding.Unicode.GetBytes(password);
        var pinned = GCHandle.Alloc(blob, GCHandleType.Pinned);
        try
        {
            var cred = new NativeCredential
            {
                Type = CRED_TYPE_GENERIC,
                TargetName = target,
                UserName = username,
                CredentialBlobSize = (uint)blob.Length,
                CredentialBlob = pinned.AddrOfPinnedObject(),
                Persist = 2,
            };
            return CredWrite(ref cred, 0);
        }
        catch
        {
            return false;
        }
        finally
        {
            pinned.Free();
        }
    }

    public static string? ReadUsername(string? target = null)
    {
        target ??= ResolveTarget();
        string? test = Environment.GetEnvironmentVariable(TestUsernameEnv);
        if (!string.IsNullOrWhiteSpace(test))
            return test.Trim();
        if (TryReadCredential(target, out string? user, out _, out _))
            return user;
        return null;
    }

    internal static bool TryReadPasswordBlob(string? target, out string? password)
    {
        password = null;
        string? testPass = Environment.GetEnvironmentVariable(TestPasswordEnv);
        if (!string.IsNullOrEmpty(testPass))
        {
            password = testPass;
            return true;
        }

        target ??= ResolveTarget();
        return TryReadCredential(target, out _, out password, out bool hasBlob) && hasBlob;
    }

    static bool TryReadCredential(string target, out string? username, out string? password, out bool hasPasswordBlob)
    {
        username = null;
        password = null;
        hasPasswordBlob = false;
        if (!OperatingSystem.IsWindows())
            return false;

        IntPtr ptr = IntPtr.Zero;
        try
        {
            if (!CredRead(target, CRED_TYPE_GENERIC, 0, out ptr))
                return false;
            var cred = Marshal.PtrToStructure<NativeCredential>(ptr);
            username = (cred.UserName ?? "").Trim();
            if (cred.CredentialBlob != IntPtr.Zero && cred.CredentialBlobSize > 0)
            {
                hasPasswordBlob = true;
                password = Marshal.PtrToStringUni(cred.CredentialBlob, (int)cred.CredentialBlobSize / 2);
            }
            return username.Length > 0;
        }
        catch
        {
            return false;
        }
        finally
        {
            if (ptr != IntPtr.Zero)
                CredFree(ptr);
        }
    }

    const uint CRED_TYPE_GENERIC = 1;

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern bool CredRead(string target, uint type, uint flags, out IntPtr credential);

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern bool CredWrite(ref NativeCredential credential, uint flags);

    [DllImport("advapi32.dll")]
    static extern void CredFree(IntPtr cred);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct NativeCredential
    {
        public uint Flags;
        public uint Type;
        public string TargetName;
        public string Comment;
        public long LastWritten;
        public uint CredentialBlobSize;
        public IntPtr CredentialBlob;
        public uint Persist;
        public uint AttributeCount;
        public IntPtr Attributes;
        public string TargetAlias;
        public string UserName;
    }
}