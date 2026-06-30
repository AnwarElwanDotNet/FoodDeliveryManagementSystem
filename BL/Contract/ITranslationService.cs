using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Contract
{
    public interface ITranslationService
    {
        Task<string> TranslateToEnglishAsync(string text);
    }
}
