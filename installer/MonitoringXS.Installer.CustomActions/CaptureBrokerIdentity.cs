using System;
using System.Diagnostics;
using System.Security.Principal;
using WixToolset.Dtf.WindowsInstaller;

namespace MonitoringXS.Installer.CustomActions;

public static class CaptureBrokerIdentity
{
    [CustomAction]
    public static ActionResult Capture(Session session)
    {
        try
        {
            using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
            using (Process process = Process.GetCurrentProcess())
            {
                SecurityIdentifier? user = identity.User;
                if (user == null || !user.IsAccountSid() || process.SessionId <= 0)
                {
                    session.Log("Monitoring XS installer could not resolve a safe interactive Broker identity.");
                    return ActionResult.Failure;
                }

                // Do not persist a Logon SID in the service command line: Windows
                // rotates Logon SIDs on every sign-out and reboot, which would
                // break the named-pipe binding until repair or reinstall.
                session["BROKER_USER_SID"] = user.Value;
                session["BROKER_LOGON_ARGUMENT"] = string.Empty;
                session["BROKER_SESSION_ID"] = process.SessionId.ToString(
                    System.Globalization.CultureInfo.InvariantCulture);
                session.Log("Monitoring XS installer resolved Broker user and session identity.");
                return ActionResult.Success;
            }
        }
        catch (Exception exception)
        {
            session.Log("Monitoring XS installer identity resolution failed: {0}", exception.GetType().Name);
            return ActionResult.Failure;
        }
    }
}
