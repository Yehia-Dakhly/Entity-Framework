using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mapping.Entities
{
    // Must Use Fluent Syntax APIs if we need to confiure Composite PK
    // or add Extra Attributes Like Grade or how the join table is created or behaves.

    // Use FLuent Syntax APIs
    // 1.Congfigure The Relationship
    // 2.Have Extra Attributes on Relationship


    /// With Fluent API → use it when you need customization:
    /// Custom join table name/columns
    /// Extra properties in the join entity
    /// Cascade delete rules
    /// Composite key control

    public class StudentCourse
    {
        [ForeignKey("Student")]
        public int StdId { get; set; }
        public int CourseId { get; set; }
        public int Grade { get; set; }
        public virtual Student Student { get; set; }
        public virtual Course Course { get; set; }
    }
}
