
using Microsoft.AspNetCore.Mvc;
using Microsoft.Reporting.NETCore;
using Mini_School.Interfaces;
using Mini_School.ViewModels;

namespace Mini_School.Controllers
{
    public class ReportsController : Controller
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IWebHostEnvironment _environment;

        public ReportsController(
            IStudentRepository studentRepository,
            IWebHostEnvironment environment)
        {
            _studentRepository = studentRepository;
            _environment = environment;
        }

        // 1. Display the report

        public IActionResult StudentReport(
            string Name,
            string StudentCode,
            string ParentName)
        {
            ViewBag.Name = Name;
            ViewBag.StudentCode = StudentCode;
            ViewBag.ParentName = ParentName;

            return View();
        }



        public IActionResult PreviewStudentReport(
            string Name,
            string StudentCode,
            string ParentName)
        {
            var report = CreateStudentReport(Name, StudentCode, ParentName);

            byte[] pdf = report.Render("PDF");

            return File(pdf, "application/pdf");
        }


        // 2. Download the report
        public IActionResult DownloadStudentReport(
            string Name,
            string StudentCode,
            string ParentName,
            string format)
        {
            var report = CreateStudentReport(Name, StudentCode, ParentName);

            string fileType;
            string contentType;
            string extension;

            switch (format?.ToUpper())
            {
                case "EXCEL":
                    fileType = "EXCELOPENXML";
                    contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    extension = "xlsx";
                    break;

                case "WORD":
                    fileType = "WORDOPENXML";
                    contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    extension = "docx";
                    break;

                default:
                    fileType = "PDF";
                    contentType = "application/pdf";
                    extension = "pdf";
                    break;
            }

            byte[] file = report.Render(fileType);

            return File(file, contentType, $"StudentReport.{extension}");
        }

        // 3. Prepare the report data
        private LocalReport CreateStudentReport(
            string Name,
            string StudentCode,
            string ParentName)
        {
            var students = _studentRepository.GetAllWithClassAndGrade();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(Name))
            {
                students = students.Where(s => s.Name.Contains(Name));
            }

            if (!string.IsNullOrWhiteSpace(StudentCode))
            {
                students = students.Where(s => s.StudentCode.Contains(StudentCode));
            }

            if (!string.IsNullOrWhiteSpace(ParentName))
            {
                students = students.Where(s => s.ParentName != null &&
                                               s.ParentName.Contains(ParentName));
            }

            // Prepare report data
            var reportData = students.Select(s => new StudentReportViewModel
            {
                StudentCode = s.StudentCode,
                StudentName = s.Name,
                DateOfBirth = s.DateOfBirth.ToString("dd/MM/yyyy"),
                Gender = s.Gender.ToString(),
                ParentName = s.ParentName,
                ParentNumber = s.ParentNumber,
                Address = s.Address,
                ClassName = s.Class?.Name ?? "",
                GradeName = s.Class?.Grade?.Name ?? ""
            }).ToList();

            // Get RDLC file path
            string reportPath = Path.Combine(
                _environment.ContentRootPath,
                "Reports",
                "StudentReport.rdlc"
            );

            // Load RDLC report
            using var reportStream = System.IO.File.OpenRead(reportPath);

            var report = new LocalReport();
            report.LoadReportDefinition(reportStream);

            // Connect data to RDLC Dataset
            report.DataSources.Add(
                new ReportDataSource("DataSet1", reportData)
            );

            return report;
        }
    }
}
