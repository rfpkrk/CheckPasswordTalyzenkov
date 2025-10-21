using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CheckPasswordTalyzenkov
{
    public static class PasswordChecker
    {
        public static bool ValidatePassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                return false;

            if (password.Length < 8 || password.Length > 30)
                return false;

            char[] specialSymbols = { '!', '@', '#', '$', '%', '^', '&', '*', '(', ')',
                                    '-', '+', '=', '[', ']', '{', '}', '|', '\\', ':',
                                    ';', '"', '\'', '<', '>', ',', '.', '?', '/' };

            if (!password.Any(c => specialSymbols.Contains(c)))
                return false;

            if (!password.Any(char.IsUpper))
                return false;

            if (!password.Any(char.IsLower))
                return false;

            if (!password.Any(char.IsDigit))
                return false;

            return true;
        }
    }
}
