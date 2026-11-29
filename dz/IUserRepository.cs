namespace dz;

public interface IUserRepository
{
    List<User> GetAll(bool onlyAdmins = false);
    User? GetById(int id);
    bool IsLoginTaken(string login, int? excludeUserId = null);
    void Add(User user);
    void Update(User user);
    void Delete(int id);
}
