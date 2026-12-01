using System;
using System.Collections.Generic;
using System.Text;

namespace WPFVekto.Models
{
    internal interface IPersistence
    {
        public void SaveToFile(string path);
        public void LoadFromFile(string path);
    }
}
