using Microsoft.Win32;
using Mo3RegUI.LocalizationResources;
using System;
using System.IO;
using System.Text;

namespace Mo3RegUI.Tasks
{
    public class Ra2RegTaskParameter : ITaskParameter
    {
        public string GameDir;
    }
    public class Ra2RegTask : ITask
    {
        // Ra2RegTask_Description: Register Red Alert 2
        public string Description => TextResource.Ra2RegTask_Description;
        public event EventHandler<TaskMessageEventArgs> ReportMessage;

        public void DoWork(ITaskParameter p)
        {
            if (p is Ra2RegTaskParameter pp)
            {
                this._DoWork(pp);
            }
            else { throw new ArgumentException(); }
        }
        private void _DoWork(Ra2RegTaskParameter p)
        {
            // Generate serial number
            var rng = new Random();
            char[] randomedChars = "0123456789".ToCharArray();
            int snLength = 22;
            var sb = new StringBuilder();
            for (int i = 0; i < snLength; i++)
            {
                _ = sb.Append(randomedChars[rng.Next(randomedChars.Length)]);
            }
            string sn = sb.ToString();

            using var HKLM_32 = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32);
            using var ra2Key = HKLM_32.CreateSubKey(@"SOFTWARE\Westwood\Red Alert 2");
            ra2Key.SetValue("Serial", sn);
            ra2Key.SetValue("Name", "Red Alert 2");
            ra2Key.SetValue("InstallPath", Path.Combine(p.GameDir, "RA2.EXE"));
            ra2Key.SetValue("SKU", 8448);
            ra2Key.SetValue("Version", 65542);

            using var yrKey = HKLM_32.CreateSubKey(@"SOFTWARE\Westwood\Yuri's Revenge");
            yrKey.SetValue("Serial", sn);
            yrKey.SetValue("Name", "Yuri's Revenge");
            yrKey.SetValue("InstallPath", Path.Combine(p.GameDir, "RA2MD.EXE"));
            yrKey.SetValue("SKU", 10496);
            yrKey.SetValue("Version", 65537);

            // Ra2RegTask_RegistryWriteSuccess: Registry write successful.
            ReportMessage(this, new TaskMessageEventArgs() { Level = MessageLevel.Info, Text = TextResource.Ra2RegTask_RegistryWriteSuccess });
        }

        //[DllImport("Blowfish.dll")]
        //private static extern int DllRegisterServer();
    }
}
