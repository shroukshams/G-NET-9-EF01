using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using ConsoleApp12.Models;

namespace ConsoleApp12.Models
{
    public class Books
    {
        public int BooksId { get; set; }
        public string Title { get; set; }

        public int ISBN { get; set; }
        public double Price { get; set; }

        public int NUM_Pages { get; set; }
        public DateTime Publication_Date { get; set; }
        public bool Current_Stock { get; set; }
}
}
