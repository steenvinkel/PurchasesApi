using System;
using System.Linq;
using Business.Models;
using Business.Repositories;
using Business.Services;
using Microsoft.AspNetCore.Mvc;
using Purchases.Helpers;

namespace Purchases.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IUserService userService, IUserSettingsRepository settingsRepository) : ControllerBase
    {
        private readonly IUserService userService = userService;

        [HttpGet]
        public ActionResult<User> Get()
        {
            var userId = HttpContext.GetUserId();

            var user = userService.Get(userId);

            user.Settings = settingsRepository.Get(userId);
            return Ok(user);
        }

        [HttpPut("Settings")]
        public ActionResult<UserSettings> PutSettings(UserSettings settings)
        {
            if ((settings.BirthDate is DateOnly birthDate && birthDate > DateOnly.FromDateTime(DateTime.UtcNow)) ||
                settings.PensionAge is < 1 or > 120)
                return BadRequest("Invalid birth date or pension age.");

            var dashboard = settings.Dashboard;
            if (dashboard is null || dashboard.ReturnRates is not { Length: > 0 } ||
                dashboard.ReturnRates.Any(rate => rate < -1 || rate > 1) ||
                dashboard.ReturnRates.Distinct().Count() != dashboard.ReturnRates.Length ||
                dashboard.AnnualWithdrawalRate is < 0 or > 1)
                return BadRequest("Invalid dashboard rates.");

            if (dashboard.PeriodsInMonths is not { Length: > 0 } ||
                dashboard.PeriodsInMonths.Any(period => period < 0 || period > 120) ||
                dashboard.PeriodsInMonths.Distinct().Count() != dashboard.PeriodsInMonths.Length ||
                !dashboard.PeriodsInMonths.Contains(dashboard.DefaultPeriodInMonths))
                return BadRequest("Invalid dashboard periods.");

            settingsRepository.Save(HttpContext.GetUserId(), settings);
            return Ok(settings);
        }
    }
}
