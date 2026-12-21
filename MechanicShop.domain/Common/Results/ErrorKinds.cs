using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.domain.Common.Results
{
    public enum  ErrorKind
    {
        Failuer ,
        Notfound ,
        UnExpected ,
        Validation ,
        Conflict ,
        Autherization,
        Forbidden
    }
}
