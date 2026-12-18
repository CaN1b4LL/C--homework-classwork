using System;
using System.Collections.Generic;
using System.Text;

namespace task_3
{
    internal interface ISort
    {
        void SortAsc();
        void SortDesc();
        void SortByParam(bool isAsc);
    }
}
