using AutoMapper;
using Core.DTOs;
using Core.DTOs.Trap.TrapRead;
using Core.Entities;
using Core.Interfaces.IRepositories;
using Core.Interfaces.IServices;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
    public class TrapReadService : ITrapReadService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public TrapReadService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<GlobalResponse> CreateTrapReading(ReadDetailsCreateDto dto)
        {
            // Getting the Trap
            Trap trap = await _unitOfWork.TrapRepository.GetFirstOrDefaultAsync(x => x.SerialNumber == dto.SerlNum);

            if (trap == null)
                return new GlobalResponse { IsSuccess = false, StatusCode = HttpStatusCode.NotFound, Message = "Trap Not Found!" };

            // Read Details 
            ReadDetails readDetails = _mapper.Map<ReadDetails>(dto);

            // Check Trap Read
            TrapRead? trapRead = await _unitOfWork.TrapReadRepository
                .GetAllQueryable()
                .Where(x => x.TrapId == trap.Id && x.Date == DateOnly.FromDateTime(DateTime.Now))
                .FirstOrDefaultAsync();

            if (trapRead is null)
            {
                // Adding [read] for the day
                await _unitOfWork.TrapReadRepository
                    .AddAsync(new TrapRead
                    {
                        TrapId = trap.Id,
                        Date = DateOnly.Parse(dto.ReadingDate),
                        ServerCreationDate = DateOnly.FromDateTime(DateTime.Now),
                        readDetails = new List<ReadDetails>() { readDetails }
                    });
            }
            else
            {
                // Adding [read details] if [read] exists
                readDetails.TrapReadId = trapRead.Id;
                await _unitOfWork.ReadDetailsRepository.AddAsync(readDetails);
            }

            if (!await _unitOfWork.SaveChangesAsync())
                return new GlobalResponse { IsSuccess = false, Message = "Failed to add read details!", StatusCode = HttpStatusCode.BadRequest };
            return new GlobalResponse { IsSuccess = true, StatusCode = HttpStatusCode.OK, Message = "Added!" };
        }
    }
}
