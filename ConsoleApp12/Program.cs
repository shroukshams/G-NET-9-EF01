using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using ConsoleApp12.Models;

namespace ConsoleApp12.Modles

{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region
           using (var context = new ApplicationDbContext())
            {
                context.Database.EnsureCreated();
                context.SaveChanges();
            }


            #endregion


            #region
            #endregion
           #region
            #endregion




            #region
            #endregion

        }
    }
}
