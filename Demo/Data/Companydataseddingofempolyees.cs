using Demo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Demo.Data
{
    internal static  class Companydataseddingofempolyees
    {





        public static bool Datasedding (Companyyydbcontext companyyydbcontext)
        {

            try
            {
                
                if (!companyyydbcontext.empolyees.Any())
                {
                    var empolyee = File.ReadAllText("files\\empolyees.Json");
                    var empolyees = JsonSerializer.Deserialize<List<Empolyee>>(empolyee); 

                    if (empolyees is not null)
                    {
                        companyyydbcontext.empolyees.AddRange(empolyees); 
                    }


                }

                return true; 
            }
            catch
            {
                return false; 
            }


        }




    }
}
