using AutoMapper;
using Core.DTOs;
using Core.DTOs.Trap;
using Core.Entities;
using Core.Interfaces.IRepositories;
using Core.Interfaces.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
    public class TrapService : ITrapService
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        public TrapService(IMapper mapper, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }
        public async Task<GlobalResponse> AddTrap(TrapCreateDto dto)
        {
            Trap trap = _mapper.Map<Trap>(dto);
            trap = await _unitOfWork.TrapRepository.AddAsync(trap);

            if (!await _unitOfWork.SaveChangesAsync())
                return new GlobalResponse { IsSuccess = false, Message = "Faild To Add Trap!", StatusCode = HttpStatusCode.BadRequest };
            return new GlobalResponse { IsSuccess = true, Message = "Created!", StatusCode = HttpStatusCode.OK };
        }
        public async Task<GlobalResponse> TrapConfigurations(string serialNumber)
        {
            var trap = await _unitOfWork.TrapRepository.GetFirstOrDefaultAsync(x => x.SerialNumber == serialNumber);

            if (trap == null) return new GlobalResponse { IsSuccess = false, Message = $"No Traps found with that serial = {serialNumber}!", StatusCode = HttpStatusCode.NotFound };

            var configurations = _mapper.Map<ConfigurationsRead>(trap);
            return new GlobalResponse<ConfigurationsRead> { Data = configurations, IsSuccess = true, Message = "Configurations retreived!", StatusCode = HttpStatusCode.OK };
        }
    }
}
