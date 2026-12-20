using System;
using System.Collections.Generic;
using System.Text;

namespace SHHSPostClient.Services
{
    public interface IDialogContent<out TResult>
    {
        event Action<TResult?>? CloseRequested;
    }
}
