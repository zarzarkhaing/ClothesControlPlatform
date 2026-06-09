namespace ClothesControlPlatform.Models
{
    namespace ClothesControlPlatform.Models
    {
        public class UserCreateRequestModel
        {
            public string FirstName { get; set; } = null!;
            public string LastName { get; set; } = null!;
            public string Email { get; set; } = null!;
            public string PasswordHash { get; set; } = null!;
            public string? Phone { get; set; }
            
        }

        public class UserCreateResponseModel
        {
            public bool IsSuccess { get; set; }
            public string Message { get; set; } = null!;
        }

        public class UserUpdateRequestModel
        {
            public string FirstName { get; set; } = null!;
            public string LastName { get; set; } = null!;
            public string Email { get; set; } = null!;
            public string PasswordHash { get; set; } = null!;
            public string? Phone { get; set; }
            public string Role { get; set; } = null!;
        }

        public class UserPatchRequestModel
        {
            public string? FirstName { get; set; }
            public string? LastName { get; set; }
            public string? Email { get; set; }
            public string? PasswordHash { get; set; }
            public string? Phone { get; set; }
            public string? Role { get; set; }
        }

        public class UserResponseModel
        {
            public bool IsSuccess { get; set; }
            public string Message { get; set; } = null!;
            public UserModel? Data { get; set; }
        }

        public class UserModel
        {
            public int UserId { get; set; }
            public string FirstName { get; set; } = null!;
            public string LastName { get; set; } = null!;
            public string Email { get; set; } = null!;
            public string PasswordHash { get; set; } = null!;
            public string? Phone { get; set; }
            public string Role { get; set; } = null!;
        }
    }
}
