using LUserMVC.Dal;
using LUserMVC.Models;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Core.Types;
using System.Collections.Generic;
using System.Linq;

namespace LUserMVC.Repository
{
    public class LoginUserRepository
    {
        private readonly LoginUserContext _context;

        public LoginUserRepository(LoginUserContext context)
        {
            _context = context;
        }

        public List<LoginUser> GetAll()
        {
            return _context.LoginUsers.ToList();
        }

        public LoginUser GetById(int id)
        {
            return _context.LoginUsers.FirstOrDefault(u => u.UserId == id);
        }

        public void Add(LoginUser user)
        {
            _context.LoginUsers.Add(user);
            _context.SaveChanges();
        }

        public void Update(LoginUser user)
        {
            _context.LoginUsers.Update(user);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var user = GetById(id);
            if (user != null)
            {
                _context.LoginUsers.Remove(user);
                _context.SaveChanges();
            }
        }

        public bool Exists(LoginUser user)
        {
            return _context.LoginUsers.Any(u =>
                u.UserId != user.UserId &&
                (u.UserName == user.UserName ||
                 u.Mobile == user.Mobile ||
                 u.Email == user.Email));
        }


       

    }
}
