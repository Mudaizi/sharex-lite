#region License Information (GPL v3)

/*
    ShareX - A program that allows you to take screenshots and share any file type
    Copyright (c) 2007-2026 ShareX Team

    This program is free software; you can redistribute it and/or
    modify it under the terms of the GNU General Public License
    as published by the Free Software Foundation; either version 2
    of the License, or (at your option) any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with this program; if not, write to the Free Software
    Foundation, Inc., 51 Franklin Street, Fifth Floor, Boston, MA  02110-1301, USA.

    Optionally you can also view the license at <http://www.gnu.org/licenses/>.
*/

#endregion License Information (GPL v3)

#nullable enable

using ShareX.HelpersLib;
using System;
using System.Text;

namespace ShareX;

internal static class ApplicationInfo
{
    internal const string Name = "sharex-lite";
    internal const string DisplayVersion = "1.0";
    internal const string MutexName = "5F2E7C3A-9D4B-4A18-8E6C-2B7D9F0A1C34";
    internal static readonly string PipeName = $"{Environment.MachineName}-{Environment.UserName}-{Name}";

    internal const ShareXBuild Build =
#if RELEASE
        ShareXBuild.Release;
#elif STEAM
        ShareXBuild.Steam;
#elif MicrosoftStore
        ShareXBuild.MicrosoftStore;
#elif DEBUG
        ShareXBuild.Debug;
#else
        ShareXBuild.Unknown;
#endif

    internal const bool Dev = false;

    internal static string VersionText
    {
        get
        {
            StringBuilder versionText = new();
            versionText.Append(DisplayVersion);
            if (Dev) versionText.Append(" Dev");
            return versionText.ToString();
        }
    }

    internal static string Title
    {
        get
        {
            string title = $"{Name} {VersionText}";
            if (ApplicationState.SettingsOrNull is { DevMode: true })
            {
                string info = Build.ToString();
                if (StartupOptions.IsAdmin)
                {
                    info += ", Admin";
                }

                title += $" ({info})";
            }

            return title;
        }
    }

    internal static string TitleShort => ApplicationState.SettingsOrNull is { DevMode: true } ? Title : Name;
}
