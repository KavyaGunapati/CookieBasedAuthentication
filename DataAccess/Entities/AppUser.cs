using Microsoft.AspNetCore.Identity;
namespace DataAccess.Entities
{
    public class AppUser
    {
        public int Id { get; set; }
        public string IdentityUserId { get; set; }=null!;
        public string FullName { get; set; }=null!;
        public string Email { get; set; }=null!;
        public IdentityUser IdentityUser { get; set; }=null!;

    }
}