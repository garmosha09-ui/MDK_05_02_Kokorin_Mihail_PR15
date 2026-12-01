using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Documents_Кокорин.Classes;

namespace Documents_Кокорин.Interfaces
{
    public interface IDocument
    {
        void Save(bool Update = false);
        List<Classes.DocumentContext> AllDocuments();
        void Delete();
    }
}
