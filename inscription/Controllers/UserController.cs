using inscription.Mappers;
using inscription.Models;
using inscription.Repositories;
using inscription.ViewModelqs.Users;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace inscription.Controllers
{
    public class UserController : Controller
        IUserRespsitorycs repo;
    public UserController(IUserRespsitorycs repo)
    {
        this.repo = repo;
    }
    {
        // GET: inscriptionController
        public ActionResult Index()
        {
            return View();
        }

        // GET: inscriptionController/Details/5
        public ActionResult Add(int id)
        {
            return View();
        }
        public ActionResult Add( RegistreVM vm)
        {
            return View();
        }
    public IActionResult Add(RegisterVM vm)
    {
        if (!ModelState.IsValid)
        {
            return View();

        }
        [HttpPost]
        User user = UserMapper.ToModel(vm);
        UserRespsitory repo = new UserRespsitory();
        repo.Add(user);


        return RedirectToAction(nameof(Index));
    }

    }
}
