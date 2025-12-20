using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilmProj
{
   public static class UserService
    {
        private const string UsernameKey = "username";

        public static string? GetUsername()
        {
            return Preferences.Get(UsernameKey, null);
        }

        public static void SaveUsername(string username)
        {
            Preferences.Set(UsernameKey, username);
        }

        public static bool HasUser()
        {
            return !string.IsNullOrWhiteSpace(GetUsername());
        }
    }
}

