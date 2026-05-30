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
    public class CartService : BaseService<TbCart, CartDto>, ICart
    {
        private readonly ITableRepository<TbCart> _repo;
        private readonly IViewRepository<CartSummaryView> viewRepo;
        
        public CartService(ITableRepository<TbCart> repo, IMapper mapper, IViewRepository<CartSummaryView> viewRepository) : base(repo, mapper)
        {
            _repo = repo;
            viewRepo = viewRepository;
        }

        public async Task<List<CartSummaryView>> GetAllCarts()
        {
           var cart = await viewRepo.GetAllAsync();
            return cart;
        }
    }
}
