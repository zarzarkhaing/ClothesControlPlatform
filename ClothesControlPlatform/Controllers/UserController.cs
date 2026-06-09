using ClothesControlPlatform.AppDbContextModels;
using ClothesControlPlatform.Models.ClothesControlPlatform.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClothesControlPlatform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _db;

            public UserController(AppDbContext db)
            {
                _db = db;
            }

            [HttpGet]
            public IActionResult GetUsers()
            {
                var lst = _db.Users
                    .Select(x => new UserModel
                    {
                        UserId = x.UserId,
                        FirstName = x.FirstName,
                        LastName = x.LastName,
                        Email = x.Email,
                        PasswordHash=x.PasswordHash,
                        Phone = x.Phone,
                        Role = x.Role
                    })
                    .ToList();

                return Ok(lst);
            }

            [HttpGet("{id}")]
            public IActionResult GetUser(int id)
            {
                var item = _db.Users.FirstOrDefault(x => x.UserId == id);

                if (item is null)
                {
                    return NotFound("User not found.");
                }

                return Ok(new UserModel
                {
                    UserId = item.UserId,
                    FirstName = item.FirstName,
                    LastName = item.LastName,
                    Email = item.Email,
                    PasswordHash = item.PasswordHash,
                    Phone = item.Phone,
                    Role = item.Role
                });
            }

            [HttpPost]
            public IActionResult CreateUser(UserCreateRequestModel requestModel)
            {
                _db.Users.Add(new User
                {
                    FirstName = requestModel.FirstName,
                    LastName = requestModel.LastName,
                    Email = requestModel.Email,
                    PasswordHash = requestModel.PasswordHash,
                    Phone = requestModel.Phone,
                    Role = "customer"
                });

                var result = _db.SaveChanges();

                return StatusCode(201, new UserCreateResponseModel
                {
                    IsSuccess = result > 0,
                    Message = result > 0
                        ? "User registered successfully"
                        : "Failed to register user"
                });
            }

            [HttpPut("{id}")]
            public IActionResult UpdateUser(int id, UserUpdateRequestModel requestModel)
            {
                var item = _db.Users.FirstOrDefault(x => x.UserId == id);

                if (item is null)
                {
                    return NotFound(new UserResponseModel
                    {
                        IsSuccess = false,
                        Message = "User not found"
                    });
                }

                item.FirstName = requestModel.FirstName;
                item.LastName = requestModel.LastName;
                item.Email = requestModel.Email;
                item.PasswordHash = requestModel.PasswordHash;
                item.Phone = requestModel.Phone;
                item.Role = requestModel.Role;

                var result = _db.SaveChanges();

                return Ok(new UserResponseModel
                {
                    IsSuccess = result > 0,
                    Message = result > 0
                        ? "User updated successfully"
                        : "Failed to update user",
                    Data = new UserModel
                    {
                        UserId = item.UserId,
                        FirstName = item.FirstName,
                        LastName = item.LastName,
                        Email = item.Email,
                        PasswordHash = item.PasswordHash,
                        Phone = item.Phone,
                        Role = item.Role
                    }
                });
            }

        [HttpPatch("{id}")]
        public IActionResult PatchUser(int id, UserPatchRequestModel requestModel)
        {
            var item = _db.Users.FirstOrDefault(x => x.UserId == id);

            if (item is null)
            {
                return NotFound(new UserResponseModel
                {
                    IsSuccess = false,
                    Message = "User not found"
                });
            }

            int count = 0;

            if (!string.IsNullOrWhiteSpace(requestModel.FirstName))
            {
                count++;
                item.FirstName = requestModel.FirstName;
            }

            if (!string.IsNullOrWhiteSpace(requestModel.LastName))
            {
                count++;
                item.LastName = requestModel.LastName;
            }

            if (!string.IsNullOrWhiteSpace(requestModel.Email))
            {
                count++;
                item.Email = requestModel.Email;
            }

            if (!string.IsNullOrWhiteSpace(requestModel.PasswordHash))
            {
                count++;
                item.PasswordHash = requestModel.PasswordHash;
            }

            if (!string.IsNullOrWhiteSpace(requestModel.Phone))
            {
                count++;
                item.Phone = requestModel.Phone;
            }

            if (!string.IsNullOrWhiteSpace(requestModel.Role))
            {
                count++;
                item.Role = requestModel.Role;
            }

            if (count == 0)
            {
                return BadRequest(new UserResponseModel
                {
                    IsSuccess = false,
                    Message = "Invalid data."
                });
            }

            var result = _db.SaveChanges();

            return Ok(new UserResponseModel
            {
                IsSuccess = result > 0,
                Message = result > 0
                    ? "User updated successfully"
                    : "Failed to update user",
                Data = new UserModel
                {
                    UserId = item.UserId,
                    FirstName = item.FirstName,
                    LastName = item.LastName,
                    Email = item.Email,
                    PasswordHash = item.PasswordHash,
                    Phone = item.Phone,
                    Role = item.Role
                }
            });
        }


    }
    }





