using RegistrationApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistrationApp.DAL
{
    public interface IUserRepository
    {
        List<UserRegistration> GetAllUsers();
        UserRegistration GetUserById(int id);
        void InsertUser(UserRegistration user);
        void UpdateUser(UserRegistration user);
        void DeleteUser(int id);
        List<StateModel> GetStates();
        List<CityModel> GetCitiesByState(int stateId);
    }
}
