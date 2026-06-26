using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TemperatEcotel.Application.Interfaces.Persistence;
using TemperatEcotel.Application.Interfaces.Services;
using TemperatEcotel.Domain.Entities;

namespace TemperatEcotel.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAnalyticsService _analyticsService;
        private readonly IUnitOfWork _unitOfWork;

        public AdminController(IAnalyticsService analyticsService, IUnitOfWork unitOfWork)
        {
            _analyticsService = analyticsService;
            _unitOfWork = unitOfWork;
        }

        [HttpGet("analytics")]
        public async Task<IActionResult> GetAnalytics()
        {
            var result = await _analyticsService.GetDashboardAnalyticsAsync();
            return Ok(result);
        }

        [HttpPost("seasonal-prices")]
        public async Task<IActionResult> AddSeasonalPrice([FromBody] SeasonalPrice seasonalPrice)
        {
            await _unitOfWork.SeasonalPrices.AddAsync(seasonalPrice);
            await _unitOfWork.CompleteAsync();
            return Ok(seasonalPrice);
        }

        [HttpPost("coupons")]
        public async Task<IActionResult> CreateCoupon([FromBody] Coupon coupon)
        {
            await _unitOfWork.Coupons.AddAsync(coupon);
            await _unitOfWork.CompleteAsync();
            return Ok(coupon);
        }

        [HttpGet("coupons")]
        public async Task<IActionResult> GetCoupons()
        {
            var result = await _unitOfWork.Coupons.GetAllAsync();
            return Ok(result);
        }
    }
}
