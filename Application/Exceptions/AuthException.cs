using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Exceptions
{
    public class AuthException : Exception
    {
        public AuthException() : base("Autentikacija neuspesna!")
        {

        }
    }
}
