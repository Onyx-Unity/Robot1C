using FlaUI.Core;
using FlaUI.UIA3;

namespace Robot.Infrastructure
{
    public class AutomationService
    {
        public void Launch(string path)
        {
            var app = Application.Launch(path);

            using (var automation = new UIA3Automation())
            {
                var window = app.GetMainWindow(automation);

                if (window != null)
                {
                    window.Focus();
                }
            }
        }

    }
}
