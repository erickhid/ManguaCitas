using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ManguaCitas.Permisos
{
    [AttributeUsage(AttributeTargets.All)]
    public class ValidarSessionAttribute : ActionFilterAttribute
    {

        public override void OnActionExecuting(ActionExecutingContext Context)
        {
            if (Context.HttpContext.Session.GetString("username") == null)
            {
                Context.Result = new RedirectResult("~/Cuenta/Login");
            }

            base.OnActionExecuting(Context);

        }
    }
}
