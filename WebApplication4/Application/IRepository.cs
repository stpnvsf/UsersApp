namespace Application
{
    public interface IRepository
    {
        Task<int> AddUserAsync(UserDTO user, string createdBy);
        Task<UserDTO> GetUserByLoginAsync(string login);
        Task ChangeAsync(string login, string name, int gender, DateTime bDay, string nameAuth);
        Task<List<UserDTO>> GetAllActiveUsersAsync();
        Task<int> SoftDeleteUserAsync(string login, string modifiedBy);
        Task<int> DeleteUserAsync(string login);
        Task<int> RecoverUserAsync(string login);
        Task ChangePasswordAsync(string login, string password, string name);
        Task ChangeLoginAsync(string login, string name);
        Task<List<UserDTO>> GetAllOlderThanAsync(int age);
    }
}