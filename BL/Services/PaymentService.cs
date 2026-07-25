using AutoMapper;
using BL.Contract;
using BL.Dtos;
using DAL.Contracts;
using Domain;
using Stripe.Climate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BL.Services
{
    public class PaymentService : BaseService<TbPayment, PaymentDto>, IPayment
    {
        private readonly IViewRepository<VwPayment> _viewRepo;
        private readonly ITableRepository<TbPayment> _repo;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;
        private readonly Iorder _orderService;
        public PaymentService(
            ITableRepository<TbPayment> repo,
            IMapper mapper,
            IViewRepository<VwPayment> viewRepository,
            IUserService userService, Iorder iorder)
            : base(repo, mapper, userService)
        {
            _viewRepo = viewRepository;
            _repo = repo;
            _mapper = mapper;
            _userService = userService;
            _orderService = iorder;
        }

        public async Task<List<PaymentResultDto>> GetAllPayments()
        {
            var payments = await _viewRepo.GetAllAsync();
            return _mapper.Map<List<PaymentResultDto>>(payments);
        }

        public async Task<Guid> CreatePaymentAsync(Guid orderId, string paymentMethod, decimal amount)
        {
            if (orderId == Guid.Empty)
                throw new ArgumentException("OrderId is required");
            var userId = _userService.GetLoggedInUser();
            var payment = new TbPayment
            {
                Id = Guid.NewGuid(),
                OrderId = orderId,
                Amount = amount,
                PaymentMethod = paymentMethod,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = userId
            };

            await _repo.AddAsync(payment, _userService.GetLoggedInUser());

            return payment.Id;
        }

        public async Task<PaymentResultDto> GetPaymentByOrderIdAsync(Guid orderId)
        {
            var payments = await _viewRepo.GetAllAsync();
            var payment = payments.FirstOrDefault(p => p.OrderId == orderId);

            if (payment == null)
                return null;

            return _mapper.Map<PaymentResultDto>(payment);
        }

        public async Task<bool> UpdatePaymentStatusAsync(Guid paymentId, string status)
        {
            var payment = await _repo.GetByIdAsync(paymentId);
            if (payment == null) return false;

            payment.UpdatedDate = DateTime.UtcNow;
            payment.UpdatedBy = _userService.GetLoggedInUser();
            await _repo.UpdateAsync(payment);

            if (status.Equals("Paid", StringComparison.OrdinalIgnoreCase))
            {
                await _orderService.AcceptOrderAsync(payment.OrderId);
            }

            return true;
        }

        public async Task<PaymentResultDto> GetPaymentByIdAsync(Guid paymentId)
        {
            var payment = await _repo.GetByIdAsync(paymentId);
            if (payment == null)
                return null;

            return _mapper.Map<PaymentResultDto>(payment);
        }

        public async Task<PaymentResultDto> ProcessPaymentAsync(Guid paymentId)
        {
            var payment = await _repo.GetByIdAsync(paymentId);

            if (payment == null)
                throw new Exception("Payment not found");

            await Task.Delay(1000);

            payment.UpdatedDate = DateTime.UtcNow;
            payment.UpdatedBy = _userService.GetLoggedInUser();

            await _repo.UpdateAsync(payment);

            return _mapper.Map<PaymentResultDto>(payment);
        }
    }
}