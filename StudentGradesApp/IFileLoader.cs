using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGradesApp
{
    public interface IFileLoader
    {
        // Метод для завантаження списку об'єктів певного типу
        // Метод поверне об'єкт Task. Коли цей Task завершиться,
        // його результатом буде List об'єктів типу T.
        // Цей список також може бути null.
        Task<List<T>> LoadAsync<T>(string filePath);
    }
}
