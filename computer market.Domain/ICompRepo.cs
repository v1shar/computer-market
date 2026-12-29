using System;
using System.Collections.Generic;
using System.Text;

namespace computer_market.Domain
{
    public interface ICompRepo
    {
        IReadOnlyList<Component> GetAll();
    }
}
