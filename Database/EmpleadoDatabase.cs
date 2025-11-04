using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen1_PM_II.Models;
using SQLite;

namespace Examen1_PM_II.Database
{
    public class EmpleadoDatabase
    {
        readonly SQLiteAsyncConnection _database;

        public EmpleadoDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            
            _database.CreateTableAsync<Empleado>().Wait();
        }

       
        public Task<List<Empleado>> GetListaEmpleado()
        {
            return _database.Table<Empleado>().ToListAsync();
        }

       
        public Task<Empleado> GetEmpleado(int id)
        {
            return _database.Table<Empleado>()
                            .Where(i => i.Id == id)
                            .FirstOrDefaultAsync();
        }

        
        public Task<int> SaveEmpleado(Empleado Empleado)
        {
            if (Empleado.Id != 0)
            {
                
                return _database.UpdateAsync(Empleado);
            }
            else
            {
               
                return _database.InsertAsync(Empleado);
            }
        }
    }
}
