using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("hotdog")]

public class HotdogControllear : ControllerBase
{
    [HttpPost]
    public IActionResult Check(IFormFile image)
    {
        using var stream = image.OpenReadStream();
        bool isHotdog = Model.AskHotdogExpert(stream);
        if (isHotdog)
        {
            return Ok("Hotdog!");
        } else
        {
            return Ok("Not hotdog!");
        }
    }
}