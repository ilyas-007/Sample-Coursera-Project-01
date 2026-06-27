using Sample_Coursera_Project_01.Models;

namespace Sample_Coursera_Project_01.Services
{
    public class UserService : IUserService
    {
        private readonly List<User> users = new();

        public List<User> GetAll()
        {
            return users;
        }

        public User? GetById(int id)
        {
            return users.FirstOrDefault(u => u.Id == id);
        }

        public void Add(User user)
        {
            users.Add(user);
        }
    }
}