using MVC_Sample_Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVC_Sample_Application.Repository
{
    public class UserDetails
    {
        public List<UserViewModel> GetUsers()
        {
                //Object Initializer Approach
            var userList = new List<UserViewModel> {
                new UserViewModel
                {
                    UserId = 1,
                    UserName = "Gunjan",
                    Company = "TCS"
                },
                new UserViewModel
                {
                    UserId = 2, 
                    UserName = "abc",
                    Company = "GlobalLogic"
                },
                new UserViewModel
                {
                    UserId = 3,
                    UserName = "xyz",
                    Company = "Capgemini"
                }
            };

            return userList;
        }
    }
}