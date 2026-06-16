using GraduationProject.Application.Common.Results;
using MediatR;

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetAllCaseStudies
{
	public class CaseStudyDto
	{
		public int Id { get; set; }

		public string Title { get; set; }

		public string? Description { get; set; }

		public string? ScanUrl { get; set; }

		public string DoctorName { get; set; }

		public bool IsViewed { get; set; }
	}
	public class GetAllCaseStudiesQuery
	 : IRequest<Result<List<CaseStudyDto>>>
	{
	}
}