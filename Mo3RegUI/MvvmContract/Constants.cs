using Mo3RegUI.LocalizationResources;

namespace Mo3RegUI.MvvmContract
{
    public static class Constants
    {
        public static string GameName => TextResource.Constants_GameName;
        public const string EnglishGameName = "Project Rush: Conquer";

        public static string AppName => TextResource.Constants_AppName;
        public const string EnglishAppName = "Register for " + EnglishGameName;

        public const string Version = "v2.7.0";
        public const string AssemblyVersion = "2.7.0.0";

        public const string CopyrightYearFrom = "2019";
        public const string CopyrightYearTo = "2026";

        public static string AuthorName => TextResource.Constants_AuthorName; // You are not supposed to remove the name here. Append your name if you have made significant changes.
        public const string EnglishAuthorName = "SadPencil"; // You are not supposed to remove the name here. Append your name if you have made significant changes.
        public const bool ShowAuthorName = true;
        public const string RepoUri = "https://github.com/SadPencil/Mo3RegUI"; // Change to your repo if you have forked it. Note: this is REQUIRED by GPLv3.

        public const string GameConfigIniName = "RA2PR.ini";
        public const string LauncherExeName = "PRLauncher.exe";
        public const string GameExeName = "gamemd.exe";
        public const string SecondaryGameExeName = "Syringe.exe";

        public static readonly string[] VulnerableAvExes = new string[] {
            "CnCNet-Spawner.dll",
            "rename.dll",
            "Syringe.exe",
            "Patches/Ares.dll",
            "Patches/EditableCSF.dll",
            "Patches/IHCore.dll",
            "Patches/IHInspector.dll",
            "Patches/IHLibList.dll",
            "Patches/Kaleidoscope.dll",
            "Patches/Phobos.dll",
            "Patches/ProjectRush.dll",
            "Patches/SIWinterIsComing.dll",
            "Patches/SyringeEx.dll",
            "Resources/clientdx.exe",
        };

        public const bool CheckDirectXRuntime = false;
        public const string CnCDDrawDllName = "Compatibility/DLL/cnc-ddraw.dll";
        public const string CnCDDrawIniName = "Compatibility/Configs/cnc-ddraw.ini";
        public const bool LauncherExeDpiUnaware = false;
        public const bool ExeRunAsAdmin = true;

        public const bool RequireBlowfishRegistration = false; // No need for Phobos
        public const bool SkipNetworkInterfaceCheck = true; // Not necessary for client version 2.12.18 or later.
        public const bool SkipRa2RegTask = false;
        public const bool CheckNonAsciiUsername = false; // No need for Phobos
        public const bool SkipXboxGameBarTask = true; // Seems no longer an issue for modern renderers.
    }
}
