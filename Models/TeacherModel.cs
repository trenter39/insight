namespace Insight.Models
{
    public class TeacherModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string AcademicRank { get; set; }
        public string Department { get; set; }
        public string FullName
        {
            get
            {
                return $"{LastName} {FirstName} {MiddleName}".Trim();
            }
        }
        public string ShortName
        {
            get
            {
                if (string.IsNullOrEmpty(LastName)) return "";
                string f = string.IsNullOrEmpty(FirstName) ? "" : $"{FirstName[0]}.";
                string m = string.IsNullOrEmpty(MiddleName) ? "" : $"{MiddleName[0]}";
                return $"{LastName} {f}. {m}.".Trim();
            }
        }
        public string FullTitle
        {
            get
            {
                string rank = string.IsNullOrEmpty(AcademicRank) ? "" : AcademicRank;
                string dept = string.IsNullOrEmpty(Department) ? "" : Department;
                if (!string.IsNullOrEmpty(rank) && !string.IsNullOrEmpty(dept))
                {
                    return $"{rank}, {dept}";
                }
                return $"{rank}{dept}";
            }
        }
    }
}
