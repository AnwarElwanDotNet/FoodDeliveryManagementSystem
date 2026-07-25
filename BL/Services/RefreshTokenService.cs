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
    public class RefreshTokenService : BaseService<TbRefreshTokens, RefreshTokenDto>, IRefreshTokens
    {
        ITableRepository<TbRefreshTokens> _repo;
        IMapper _mapper;
        private readonly IUserService _userService;
        public RefreshTokenService(ITableRepository<TbRefreshTokens> repo, IMapper mapper,
            IUserService userService) : base(repo, mapper, userService)
        {
            _repo = repo;
            _mapper = mapper;
            _userService = userService;
        }

        public async Task<bool> Refresh(RefreshTokenDto tokenDto)
        {
            var tokenList = await _repo.GetListAsync(a => a.UserId == tokenDto.UserId && a.CurrentState == 1);
            foreach (var dbToken in tokenList)
            {
               await _repo.ChangeStatusAsync(dbToken.Id, Guid.Parse(tokenDto.UserId), RecordStatus.Active);
            }

            var dbTokens = _mapper.Map<RefreshTokenDto, TbRefreshTokens>(tokenDto);
            var userId = _userService.GetLoggedInUser();
           await _repo.AddAsync(dbTokens, userId);
            return true;
        }
    }

}
