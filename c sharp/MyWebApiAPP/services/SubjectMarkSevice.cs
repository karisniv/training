using MyWebApiAPP.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Collections.Generic;
namespace MyWebApiAPP.Services{
    public class SubjectMarkService{
        private readonly AppDbContext dbContext;
        public SubjectMarkService(AppDbContext _dbContext)
        {
            dbContext = _dbContext;
        }
        public async Task<List<SubjectMark>> GetAllSubjectMarks()
        {
            return await dbContext.SubMark.ToListAsync();
        }
        public async Task<SubjectMark?> GetSubjectMarkById(int id)
        {
            return await dbContext.SubMark.FindAsync(id);
        }
        public async Task<SubjectMark> AddSubjectMark(SubjectMark subjectMark)
        {
            dbContext.SubMark.Add(subjectMark);
            await dbContext.SaveChangesAsync();
            return subjectMark;
        }

    }
}