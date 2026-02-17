using BlazorDemoWithApi.ApiData.Modal;
namespace BlazorDemoWithApi.ApiData.RepositoryI
{
    public interface IUserRepo
    {
        public Task<List<MdlUser>> UserListansc();
        public Task<int> Userlogin(string username);
        public Task<bool> UserRegisteransc(MdlUser mdlUser);
        public Task<bool> Usermodifyansc(MdlUser mdlUser);
        public Task<bool> DeleteUserAsync(int id);
    }
}
