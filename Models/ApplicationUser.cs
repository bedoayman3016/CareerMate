using Microsoft.AspNetCore.Identity;    
using System.ComponentModel.DataAnnotations; 
namespace CareerMate.Models        
{
   

    public enum UserType { Candidate = 0, Employer = 1 }

    public enum ExperienceLevel { Junior = 0, Mid = 1, Senior = 2 }

    public enum JobSearchStatus { NotLooking = 0, Open = 1, ActivelyLooking = 2 }
 

    public enum EmploymentStatus { Unemployed = 0, Employed = 1, Freelancing = 2 }

    public enum PreferredJobType { FullTime = 0, PartTime = 1, Contract = 2, Internship = 3 }
   

    public class ApplicationUser : IdentityUser
    

    {
        [MaxLength(120)]                      
        public string? FullName { get; set; } 

        public UserType UserType { get; set; } = UserType.Candidate;
       

        [Url, MaxLength(400)]                
        public string? LinkedInUrl { get; set; }

        [Url, MaxLength(400)]               
        public string? ResumeUrl { get; set; }  

        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
      

        public ExperienceLevel ExperienceLevel { get; set; } = ExperienceLevel.Junior;
        

        public JobSearchStatus JobSearchStatus { get; set; } = JobSearchStatus.NotLooking;

        public EmploymentStatus EmploymentStatus { get; set; } = EmploymentStatus.Unemployed;

        public PreferredJobType PreferredJobType { get; set; } = PreferredJobType.FullTime;
   

        public ICollection<Application> Applications { get; set; } = new List<Application>();
       
        public ICollection<Note> Notes { get; set; } = new List<Note>();


        public ICollection<Company> Companies { get; set; } = new List<Company>();
    }
}
