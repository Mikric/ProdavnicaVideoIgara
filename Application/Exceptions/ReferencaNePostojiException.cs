using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Exceptions
{
    public class ReferencaNePostojiException:Exception
    {
        public ReferencaNePostojiException(string poruka) : base(poruka)
        {
            
        }
    }
}
