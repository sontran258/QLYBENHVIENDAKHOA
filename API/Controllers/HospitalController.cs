using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController, Route("api")]
public abstract class HospitalController : ControllerBase
{
    protected const string Stay = "admissions/{id:int}/";
    protected Account Actor => (Account)HttpContext.Items[typeof(Account)]!;
}
