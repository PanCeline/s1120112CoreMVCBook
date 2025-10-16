using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using _411201126CoreMVC.Models;

namespace _411201126CoreMVC.Data
{
    public class TourSurveyContext : DbContext
    {
        public TourSurveyContext (DbContextOptions<TourSurveyContext> options)
            : base(options)
        {
        }

        public DbSet<_411201126CoreMVC.Models.Student> Student { get; set; } = default!;
        public DbSet<_411201126CoreMVC.Models.Spot> Spot { get; set; } = default!;
    }
}
