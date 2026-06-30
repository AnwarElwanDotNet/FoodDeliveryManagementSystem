using AutoMapper;
using BL.Contract;
using BL.Dtos;
using DAL.Contracts;
using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Services
{
    public class PaymentService : BaseService<TbPayment, PaymentDto>, IPayment
    {
        private readonly IViewRepository<VwPayment> _repo;
        private readonly IMapper _mapper;
        public PaymentService(ITableRepository<TbPayment> repo, IMapper mapper, IViewRepository<VwPayment> viewRepository,IUserService userService) 
            : base(repo, mapper, userService)
        {
            _repo = viewRepository;
            _mapper = mapper;
        }

        public async Task<List<PaymentResultDto>> GetAllPayments()
        {
            var payments = await _repo.GetAllAsync();

            return _mapper.Map<List<PaymentResultDto>>(payments);
        }
    }
}
