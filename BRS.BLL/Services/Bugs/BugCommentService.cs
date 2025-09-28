using AutoMapper;
using BRS.BLL.DTOs.Bugs;
using BRS.BLL.Interfaces;
using BRS.BLL.Services.Notifications;
using BRS.BLL.Services.WebSockets;
using BRS.DAL.Interfaces;
using BRS.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BRS.BLL.Services.Bugs
{
    public class BugCommentService : IBugCommentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly INotificationService _notificationService;

        private readonly WebSocketConnectionManager _wsManager;

        public BugCommentService(IUnitOfWork unitOfWork, IMapper mapper, WebSocketConnectionManager wsManager, INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _wsManager = wsManager;
            _notificationService = notificationService;
        }

        public async Task<IEnumerable<BugCommentDto>> GetCommentsByBugIdAsync(int bugId)
        {
            //  fetch comments with User included
            var comments = await _unitOfWork.BugComments.GetCommentsByBugIdAsync(bugId);
            return _mapper.Map<IEnumerable<BugCommentDto>>(comments);
        }
        // Vote (upvote or downvote)
        public async Task<bool> VoteAsync(int commentId, int userId, bool isUpvote)
        {
            var comment = await _unitOfWork.BugComments.GetByIdWithVotesAsync(commentId);
            if (comment == null) return false;

            var existingVote = await _unitOfWork.BugCommentVotes.GetUserVoteAsync(commentId, userId);

            if (existingVote != null)
            {
                // Change vote if different
                if (existingVote.IsUpvote != isUpvote)
                {
                    existingVote.IsUpvote = isUpvote;
                    await _unitOfWork.BugCommentVotes.UpdateAsync(existingVote);
                    await _unitOfWork.CompleteAsync();
                }
            }
            else
            {
                // Create new vote
                var vote = new BugCommentVote
                {
                    BugCommentId = commentId,
                    UserId = userId,
                    IsUpvote = isUpvote,
                    CreatedAt = DateTime.UtcNow
                };
                await _unitOfWork.BugCommentVotes.AddAsync(vote);
                await _unitOfWork.CompleteAsync();
            }

            return true;
        }

        // Count upvotes
        public async Task<int> GetUpvotesAsync(int commentId)
        {
            var comment = await _unitOfWork.BugComments.GetByIdWithVotesAsync(commentId);
            if (comment?.Votes == null) return 0;
            return comment.Votes.Count(v => v.IsUpvote);
        }

        // Count downvotes
        public async Task<int> GetDownvotesAsync(int commentId)
        {
            var comment = await _unitOfWork.BugComments.GetByIdWithVotesAsync(commentId);
            if (comment?.Votes == null) return 0;
            return comment.Votes.Count(v => !v.IsUpvote);
        }






        public async Task<IEnumerable<BugCommentDto>> GetThreadedCommentsByBugIdAsync(int bugId)
        {
            // Fetch all comments for the bug, including User and Votes
            var comments = await _unitOfWork.BugComments.GetCommentsByBugIdAsync(bugId);

            // Create a lookup dictionary for easy parent-child mapping
            var lookup = comments.ToDictionary(c => c.Id);
            var roots = new List<BugComment>();

            foreach (var comment in comments)
            {
                if (comment.ParentCommentId.HasValue && lookup.ContainsKey(comment.ParentCommentId.Value))
                {
                    var parent = lookup[comment.ParentCommentId.Value];

                    // Only attach replies to root comments
                    if (!parent.ParentCommentId.HasValue)
                    {
                        parent.Replies ??= new List<BugComment>();
                        if (!parent.Replies.Any(r => r.Id == comment.Id))
                            parent.Replies.Add(comment);
                    }
                }
                else
                {
                    if (!roots.Any(r => r.Id == comment.Id))
                        roots.Add(comment);
                }
            }

            // Map roots to DTOs
            var rootDtos = _mapper.Map<List<BugCommentDto>>(roots);

            // Compute Upvotes/Downvotes for root and replies
            foreach (var rootDto in rootDtos)
            {
                var originalRoot = roots.First(r => r.Id == rootDto.Id);
                rootDto.Upvotes = originalRoot.Votes?.Count(v => v.IsUpvote) ?? 0;
                rootDto.Downvotes = originalRoot.Votes?.Count(v => !v.IsUpvote) ?? 0;

                if (rootDto.Replies != null)
                {
                    foreach (var replyDto in rootDto.Replies)
                    {
                        var originalReply = originalRoot.Replies.First(r => r.Id == replyDto.Id);
                        replyDto.Upvotes = originalReply.Votes?.Count(v => v.IsUpvote) ?? 0;
                        replyDto.Downvotes = originalReply.Votes?.Count(v => !v.IsUpvote) ?? 0;

                        // Keep only 2 levels
                        replyDto.Replies = null;
                    }
                }
            }

            return rootDtos;
        }


        public async Task<BugCommentDto?> GetByIdAsync(int id)
        {
            var comment = await _unitOfWork.BugComments.GetByIdWithVotesAsync(id);

            if (comment == null) return null;

            return new BugCommentDto
            {
                Id = comment.Id,
                BugId = comment.BugId,
                UserId = comment.UserId,
                UserName = comment.User.Username,
                Content = comment.Content,
                CreatedAt = comment.CreatedAt,
                ParentCommentId = comment.ParentCommentId,
                Upvotes = comment.Votes.Count(v => v.IsUpvote),
                Downvotes = comment.Votes.Count(v => !v.IsUpvote)
            };
        }



        public async Task<BugCommentDto> CreateAsync(CreateBugCommentDto dto)
        {
            if (dto.ParentCommentId.HasValue)
            {
                var parent = await _unitOfWork.BugComments.GetByIdAsync(dto.ParentCommentId.Value);

                if (parent == null)
                    throw new ArgumentException("Parent comment does not exist.");

                if (parent.ParentCommentId.HasValue)
                    throw new InvalidOperationException("Cannot reply to a reply. Replies are allowed only on root comments.");
            }

            var entity = _mapper.Map<BugComment>(dto);
            entity.CreatedAt = DateTime.UtcNow;

            var added = await _unitOfWork.BugComments.AddAsync(entity);
            await _unitOfWork.CompleteAsync();

            // fetch with User included
            var saved = await _unitOfWork.BugComments.GetByIdWithUserAsync(added.Id);

            var bug = await _unitOfWork.Bugs.GetByIdAsync(saved.BugId);
            if (bug != null && saved.User != null)
            {
                var message = $"{saved.User.Username} commented on Bug #{bug.Id}: \"{saved.Content}\"";
                await _wsManager.SendMessageAsync(message);
            }
            if (bug != null && saved.User != null)
            {
                var message = $" {saved.User.Username} commented on Bug #{bug.Id}: \"{saved.Content}\"";
                await _wsManager.SendMessageAsync(message);

                var bugReporter = await _unitOfWork.Users.GetByIdAsync(bug.ReportedBy);
                if (bugReporter != null && bugReporter.Id != saved.User.Id)
                {
                    await _notificationService.AddAsync(
                        bugReporter.Id,
                        message,
                        "BugComment",
                        new { bugId = bug.Id, commentId = saved.Id }
                    );
                }
            }



            var dtoResult = _mapper.Map<BugCommentDto>(saved);
            if (dtoResult.ParentCommentId.HasValue)
                dtoResult.Replies = null;

            return dtoResult;
        }
 
        public async Task<bool> UpdateAsync(int id, CreateBugCommentDto dto)
        {
            var existing = await _unitOfWork.BugComments.GetByIdWithUserAsync(id);
            if (existing == null) return false;

            //  Validate parent comment rules (same as in CreateAsync)
            if (dto.ParentCommentId.HasValue && dto.ParentCommentId.Value != 0)
            {
                var parent = await _unitOfWork.BugComments.GetByIdAsync(dto.ParentCommentId.Value);

                if (parent == null)
                    throw new ArgumentException("Parent comment does not exist.");

                if (parent.ParentCommentId.HasValue)
                    throw new InvalidOperationException("Cannot reply to a reply. Replies are allowed only on root comments.");

                existing.ParentCommentId = dto.ParentCommentId;
            }
            else
            {
                existing.ParentCommentId = null;
            }

            //  Update the other fields
            existing.Content = dto.Content;
            existing.UserId = dto.UserId;
            existing.BugId = dto.BugId;

            var updated = await _unitOfWork.BugComments.UpdateAsync(existing);
            if (updated) await _unitOfWork.CompleteAsync();

            return updated;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var deleted = await _unitOfWork.BugComments.DeleteAsync(id);
            if (deleted) await _unitOfWork.CompleteAsync();
            return deleted;
        }
    }
}
