using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BRS.BLL.DTOs.Notifications;
using BRS.BLL.DTOs.Users;
using BRS.BLL.DTOs.Tasks;
using BRS.DAL.Models;
using BRS.BLL.DTOs.Project;
using BRS.BLL.DTOs.Bugs;
using BRS.BLL.DTOs.Stories;
using BRS.BLL.DTOs.ProjectMember;

namespace BRS.BLL.Profiles
{
    public class NotificationProfile: Profile
    {
        public NotificationProfile()
        {
            CreateMap<Notification, NotificationDto>();
            CreateMap<TaskEntity, TaskDto>();
            CreateMap<User, UserDto>();
            CreateMap<Project, ProjectDto>();
            CreateMap<BugComment, BugCommentDto>();
            CreateMap< Bug, BugDto>();
            CreateMap<Story, StoryDto>();
            CreateMap<ProjectMember, ProjectMemberDto>();
        }

    }
}
