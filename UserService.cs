using RegistrationApp.DAL;
using RegistrationApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistrationApp.BLL
{
    public class UserService:IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public List<UserRegistration> GetAllUsers()
        {
            return _repo.GetAllUsers();
        }

        public UserRegistration GetUserById(int id)
        {
            return _repo.GetUserById(id);
        }

        public void SaveUser(UserRegistration user)
        {
            if (user.Id == 0)
                _repo.InsertUser(user);
            else
                _repo.UpdateUser(user);
        }

        public void DeleteUser(int id)
        {
            _repo.DeleteUser(id);
        }

        public List<StateModel> GetStates()
        {
            return _repo.GetStates();
        }

        public List<CityModel> GetCitiesByState(int stateId)
        {
            return _repo.GetCitiesByState(stateId);
        }
    }
}
