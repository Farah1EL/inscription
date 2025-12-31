using inscription.Models;
using inscription.ViewModelqs.Users;

namespace inscription.Mappers
{
    public class UserMapper
    { 
        public static User ToModels (RegistreVM vm)
        { 


            User user = new User();
            login = vm.login;
            password = vm.password;
            nom = vm.nom;
            prenom = vm.prenom;
            return new User
        }
         

        
    }
}
