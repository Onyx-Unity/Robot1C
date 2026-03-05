using Robot.Core.Interfaces;
using Robot.Infrastructure;
using System.Diagnostics;

namespace Robot.Core.Scenarios
{
    public class CreateScenario : IScenario
    {
        public string Name => "Create1C";
        private readonly AutomationService? automation;

        public CreateScenario(AutomationService automation)
        {
            this.automation = automation;
        }

        public void Execute()
        {
            string exePath = @"C:\Program Files (x86)\1cv8t\common\1cestartt.exe";

            // Process.Start(exePath);
            Thread.Sleep(2000);

            // string args = @"ENTERPRISE /F ""C:\Users\danil\OneDrive\Документы\InfoBase3""";
            string dbName = "Тест1";
            string args = $@"ENTERPRISE /IBName ""{dbName}""";

            Process.Start(exePath, args);
        }
    }
}