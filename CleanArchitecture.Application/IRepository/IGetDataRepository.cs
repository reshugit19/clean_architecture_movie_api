using CleanArchitecture.Application.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.IRepository
{
    public interface IGetDataRepository
    {
        Task<IEnumerable<GetDataDto>> GetDataAsync();
    }
}
