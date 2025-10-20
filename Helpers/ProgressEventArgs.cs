using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OmnipongUtil.Models;

namespace OmnipongUtil.Helpers
{
    public class ProgressEventArgs : EventArgs
    {
        public string ProgressText { get; private set; }
        public string Message => ProgressText; // Add alias for compatibility
        public LogLevel Level { get; private set; }

        public ProgressEventArgs(string progressText, LogLevel level = LogLevel.Info)
        {
            ProgressText = progressText;
            Level = level;
        }
    }
}

