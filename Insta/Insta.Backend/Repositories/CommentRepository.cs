using Insta.Backend.Models;

namespace Insta.Backend.Repositories;

public class CommentRepository : ICommentRepository
{
    private List<Comment> Comments { get; } = [];

    public Task<Comment> AddAsync(Comment comment)
    {
        Comments.Add(comment);
        return Task.FromResult(comment);
    }
    
    public Task<IEnumerable<Comment>> GetForPhotoAsync(Guid photoId)
    {
        return Task.FromResult(Comments.Where(c => c.PhotoId == photoId));
    }
    
    public Task DeleteAsync(Guid commentId)
    {
        Comments.RemoveAll(c => c.Id == commentId);
        return Task.CompletedTask;
    }
    
    public Task<Comment?> GetAsync(Guid commentId)
    {
        return Task.FromResult(Comments.FirstOrDefault(c => c.Id == commentId));
    }
    
    public Task<Comment?> EditAsync(Comment comment)
    {
        var existingComment = Comments.FirstOrDefault(c => c.Id == comment.Id);
        if (existingComment == null) return Task.FromResult<Comment?>(null);
        Comments.Remove(existingComment);
        Comments.Add(comment);
        return Task.FromResult<Comment?>(comment);
    }
    
    public Task<IEnumerable<Comment>> GetAllAsync()
    {
        return Task.FromResult(Comments.AsEnumerable());
    }
}