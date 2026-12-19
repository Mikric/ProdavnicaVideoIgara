using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Exceptions
{
    public class VideoIgraVecPostojiException : Exception
    {
        public VideoIgraVecPostojiException(string naziv, int godina): base($"Video igra {naziv} iz godine {godina} vec postoji.")
        {

        }
    }
}
