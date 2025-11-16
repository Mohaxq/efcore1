using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace efcoreITI.models
{
    [PrimaryKey(nameof(stud_id), nameof(course_id))]
    internal class Stud_course
    {
        public int stud_id { get; set; }
        
        public int course_id { get; set; }
        public int Grade { get; set; }
    }
}
