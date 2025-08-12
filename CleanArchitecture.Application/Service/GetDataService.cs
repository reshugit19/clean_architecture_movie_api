using CleanArchitecture.Application.Dto;
using CleanArchitecture.Application.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.Service
{
    public class GetDataService
    {
        private readonly IGetDataRepository _getDataRepository;

        public GetDataService(IGetDataRepository getDataRepository)
        {
            _getDataRepository = getDataRepository;
        }

        public async Task<IEnumerable<GetDataDto>> GetDataAsync()
        {
            return await _getDataRepository.GetDataAsync();
        }
    }
}
