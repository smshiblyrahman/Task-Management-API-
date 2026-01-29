using AutoMapper;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.DTOs.Project;
using TaskManagementAPI.Entities;
using TaskManagementAPI.Repositories.Interfaces;
using TaskManagementAPI.Services.Interfaces;

namespace TaskManagementAPI.Services.Implementations
{
    public class ProjectService : IProjectService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<ProjectService> _logger;

        public ProjectService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<ProjectService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ProjectDto?> GetByIdAsync(int id, int userId, bool isAdmin)
        {
            var project = await _unitOfWork.Projects.GetProjectWithDetailsAsync(id);
            
            if (project == null)
            {
                return null;
            }

            // Check access
            if (!isAdmin && !await _unitOfWork.Projects.IsUserMemberAsync(id, userId))
            {
                return null;
            }

            return _mapper.Map<ProjectDto>(project);
        }

        public async Task<ProjectDetailDto?> GetDetailsByIdAsync(int id, int userId, bool isAdmin)
        {
            var project = await _unitOfWork.Projects.GetProjectWithDetailsAsync(id);
            
            if (project == null)
            {
                return null;
            }

            if (!isAdmin && !await _unitOfWork.Projects.IsUserMemberAsync(id, userId))
            {
                return null;
            }

            return _mapper.Map<ProjectDetailDto>(project);
        }

        public async Task<PagedResponse<ProjectDto>> GetProjectsAsync(
            ProjectQueryParameters parameters, int userId, bool isAdmin)
        {
            var pagedProjects = await _unitOfWork.Projects.GetProjectsAsync(parameters, userId, isAdmin);
            var projectDtos = _mapper.Map<List<ProjectDto>>(pagedProjects.Data);
            
            return new PagedResponse<ProjectDto>(
                projectDtos, 
                pagedProjects.TotalRecords, 
                pagedProjects.PageNumber, 
                pagedProjects.PageSize);
        }

        public async Task<ProjectDto?> CreateAsync(CreateProjectDto dto, int ownerId)
        {
            var project = new Project
            {
                Name = dto.Name,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                OwnerId = ownerId
            };

            await _unitOfWork.Projects.AddAsync(project);
            await _unitOfWork.SaveChangesAsync();

            // Add members
            foreach (var memberId in dto.MemberIds)
            {
                await _unitOfWork.Projects.AddMemberAsync(project.Id, memberId);
            }
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Project created: {ProjectId} by user {UserId}", project.Id, ownerId);
            
            return await GetByIdAsync(project.Id, ownerId, true);
        }

        public async Task<ProjectDto?> UpdateAsync(int id, UpdateProjectDto dto, int userId, bool isAdmin)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(id);
            
            if (project == null)
            {
                return null;
            }

            // Check if user is owner or admin
            if (!isAdmin && project.OwnerId != userId)
            {
                return null;
            }

            project.Name = dto.Name;
            project.Description = dto.Description;
            project.StartDate = dto.StartDate;
            project.EndDate = dto.EndDate;
            project.IsCompleted = dto.IsCompleted;

            await _unitOfWork.Projects.UpdateAsync(project);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Project updated: {ProjectId}", id);
            return await GetByIdAsync(id, userId, isAdmin);
        }

        public async Task<bool> DeleteAsync(int id, int userId, bool isAdmin)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(id);
            
            if (project == null)
            {
                return false;
            }

            if (!isAdmin && project.OwnerId != userId)
            {
                return false;
            }

            // Soft delete
            project.IsDeleted = true;
            await _unitOfWork.Projects.UpdateAsync(project);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Project deleted: {ProjectId}", id);
            return true;
        }

        public async Task<bool> AddMemberAsync(int projectId, int memberId, int userId, bool isAdmin)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(projectId);
            
            if (project == null)
            {
                return false;
            }

            if (!isAdmin && project.OwnerId != userId)
            {
                return false;
            }

            await _unitOfWork.Projects.AddMemberAsync(projectId, memberId);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Member {MemberId} added to project {ProjectId}", memberId, projectId);
            return true;
        }

        public async Task<bool> RemoveMemberAsync(int projectId, int memberId, int userId, bool isAdmin)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(projectId);
            
            if (project == null)
            {
                return false;
            }

            if (!isAdmin && project.OwnerId != userId)
            {
                return false;
            }

            await _unitOfWork.Projects.RemoveMemberAsync(projectId, memberId);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Member {MemberId} removed from project {ProjectId}", memberId, projectId);
            return true;
        }
    }
}
