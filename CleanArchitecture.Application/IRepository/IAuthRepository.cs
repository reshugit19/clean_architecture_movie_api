using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.IRepository
{
    public interface IAuthRepository
    {
        Task<bool> ValidateUserAsync(string username, string password);
    }
}
