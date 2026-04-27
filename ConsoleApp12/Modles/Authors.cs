using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using ConsoleApp12.Models;

namespace ConsoleApp12.Models
{
public class Authors
    {
        public int Id { get; set; }
        public string First_Name { get; set; }
        public string Last_Name { get; set; }
            public string Email { get; set; }
            public DateTime Birth_Date { get; set; }
        public string Biography { get; set; }


    }
}
