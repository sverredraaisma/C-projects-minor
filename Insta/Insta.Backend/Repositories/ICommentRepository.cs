using Insta.Backend.Models;

namespace Insta.Backend.Repositories;

public interface ICommentRepository
{
    Task<Comment> AddAsync(Comment comment);
    Task<IEnumerable<Comment>> GetForPhotoAsync(Guid photoId);
    Task DeleteAsync(Guid commentId);
    Task<Comment?> GetAsync(Guid commentId);
    Task<Comment?> EditAsync(Comment comment);
    Task<IEnumerable<Comment>> GetAllAsync();
}