using RegistrationApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistrationApp.BLL
{
    public interface IUserService
    {
        List<UserRegistration> GetAllUsers();
        UserRegistration GetUserById(int id);
        void SaveUser(UserRegistration user);
        void DeleteUser(int id);
        List<StateModel> GetStates();
        List<CityModel> GetCitiesByState(int stateId);
    }
}
