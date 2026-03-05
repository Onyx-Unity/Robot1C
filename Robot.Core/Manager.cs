using Robot.Core.Interfaces;
using Robot.Infrastructure.Persistence;
using Robot.Domain.Entities;

namespace Robot.Core
{
    public class Manager
    {
        private readonly DataBase? dataBase;
        private readonly IEnumerable<IScenario>? scenario;

        public Manager(DataBase dataBase, IEnumerable<IScenario> scenario)
        {
            this.dataBase = dataBase;
            this.scenario = scenario;
        }

        public void RunScenario(string name)
        {
            var scenarios = scenario?.FirstOrDefault(s => s.Name == name);

            Console.WriteLine($"Попытка запустить сценарий: {name}");
            var scenarioss = scenario?.FirstOrDefault(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (scenarios == null)
            {
                dataBase?.InsertLog(new ExecutionLog { Timestamp = DateTime.Now, ScenarioName = name, Message = "Сценарий не найден", Status = "Error" });
                return;
            }

            try
            {
                dataBase?.InsertLog(new ExecutionLog { Timestamp = DateTime.Now, ScenarioName = name, Message = "Сценарий запущен", Status = "Info" });
                scenarios.Execute();
                dataBase?.InsertLog(new ExecutionLog { Timestamp = DateTime.Now, ScenarioName = name, Message = "Сценарий успешно завершен", Status = "Succes" });
            }
            catch (Exception ex)
            {
                dataBase?.InsertLog(new ExecutionLog { Timestamp = DateTime.Now, ScenarioName = name, Message = $"{ex}", Status = "Error" });
            }
        }
    }
}