using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using BRS.WebFramework.Resources;

namespace BRS.WebFramework
{
    public abstract class BaseController : ControllerBase
    {
        protected readonly IStringLocalizer<SharedResource> _localizer;

        protected BaseController(IStringLocalizer<SharedResource> localizer)
        {
            _localizer = localizer;
        }

         protected IActionResult LocalizedResponse<T>(
    T       result,
            string successKey,
            string failureKey,
            string? extraMessage = null)
            {
                if (result == null || (result is IEnumerable<object> enumerable && !enumerable.Any()))
                 {
                var failMessage = _localizer[failureKey].Value;
                if (!string.IsNullOrEmpty(extraMessage))
                    failMessage = $"{failMessage} - {extraMessage}";

                return NotFound(new
                {
                    data = result,
                    message = failMessage
                });
            }

            var successMessage = _localizer[successKey].Value;

            return Ok(new
            {
                data = result,
                message = successMessage
            });
        }
        protected IActionResult LocalizedSuccess(string successKey, object? data = null)
        {
            return Ok(new
            {
                data,
                message = _localizer[successKey].Value
            });
        }

        protected IActionResult LocalizedFailure(string failureKey, string? extraMessage = null)
        {
            var failMessage = _localizer[failureKey].Value;
            if (!string.IsNullOrEmpty(extraMessage))
                failMessage = $"{failMessage} - {extraMessage}";

            return BadRequest(new { message = failMessage });
        }
    }
}
