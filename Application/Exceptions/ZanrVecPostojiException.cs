using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Exceptions
{
    public class ZanrVecPostojiException : Exception
    {
        public ZanrVecPostojiException(string naziv) : base($"Zanr {naziv} vec postoji!")
        {

        }
    }
}
