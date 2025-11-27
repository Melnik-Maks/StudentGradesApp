using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGradesApp
{
    public interface IFileSaver
    {
        // Метод для збереження списку об'єктів певного типу
        // Task - асинхронна операція
        Task SaveAsync<T>(string filePath, List<T> data);
    }
}
