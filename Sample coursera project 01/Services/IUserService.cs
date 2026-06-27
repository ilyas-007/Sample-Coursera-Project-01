using Sample_Coursera_Project_01.Models;

namespace Sample_Coursera_Project_01.Services
{
    public interface IUserService
    {
        List<User> GetAll();
        User? GetById(int id);
        void Add(User user);
    }
}