using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hospital_System.Migrations
{
    /// <inheritdoc />
    public partial class AddDataInDoctorModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("INSERT INTO Doctors (Name, Specialization, Description, Img)VALUES(    'Dr. Ahmed Hassan',    'Cardiology',    'Senior cardiologist with more than 12 years of experience in diagnosing and treating heart diseases. Specialized in hypertension, heart failure, and preventive cardiology.',    'team-1.jpg');INSERT INTO Doctors (Name, Specialization, Description, Img)VALUES(    'Dr. Mohamed Adel',    'Neurology',    'Experienced neurologist focused on treating disorders of the brain and nervous system, including migraines, epilepsy, and stroke rehabilitation.',    'team-2.jpg');INSERT INTO Doctors (Name, Specialization, Description, Img)VALUES(    'Dr. Mahmoud Ali',    'Dermatology',    'Professional dermatologist with expertise in skin care, acne treatment, hair loss therapy, and cosmetic dermatology procedures.',    'team-3.jpg');INSERT INTO Doctors (Name, Specialization, Description, Img)VALUES(    'Dr. Mostafa Ibrahim',    'Pediatrics',    'Dedicated pediatrician caring for infants and children with extensive experience in child nutrition, vaccinations, and developmental health.',    'team-4.jpg');INSERT INTO Doctors (Name, Specialization, Description, Img)VALUES(    'Dr. Omar Khaled',    'Orthopedics',    'Orthopedic specialist skilled in treating bone and joint injuries, sports injuries, fractures, and arthritis management.',    'team-5.jpg');INSERT INTO Doctors (Name, Specialization, Description, Img)VALUES(    'Dr. Youssef Samir',    'Ophthalmology',    'Eye specialist with strong experience in vision correction, cataract treatment, glaucoma management, and comprehensive eye examinations.',    'team-6.jpg');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("delete from Doctors");
        }
    }
}
