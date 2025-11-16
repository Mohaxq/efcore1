using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace efcoreITI.models
{
    [PrimaryKey(nameof(course_id), nameof(instructor_id))]
    internal class Course_Instructor
    {
        public int course_id { get; set; }
        public int instructor_id { get; set; }
        public string Evaluation { get; set; }
    }
}
