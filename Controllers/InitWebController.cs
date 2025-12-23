using InitWeb.Business_logic;
using InitWeb.Models;
using System.Collections.Generic;
using System.Web.Mvc;

namespace InitWeb.Controllers
{
    // Attribute routing ensures no conflicts
    [RoutePrefix("")] // empty prefix for root URL
    public class InitWebController : Controller
    {
        private readonly DDRigBS _ddRigBS;

        public InitWebController()
        {
            _ddRigBS = new DDRigBS();
        }

        // GET: / or /Index
        [Route("")]       // matches /
        [Route("Index")]  // matches /Index
        public ActionResult Index()
        {
            ViewBag.Selected = "Index";

            var rigBarModels = new List<RigBarModel>();
            rigBarModels.AddRange(_ddRigBS.GetBarcStat("DDrig1"));
            rigBarModels.AddRange(_ddRigBS.GetBarcStat("DDrig2"));

            return View(rigBarModels); // Looks for Views/InitWeb/Index.cshtml
        }
    }
}
