using Insta.Backend.Models;
using Insta.Backend.Repositories;
using Insta.DTO;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Insta.Backend.Endpoints;

public static class CommentEndpoints
{
    public static void MapCommentEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/comments").WithTags("Comments");
        
        group.MapGet("/", GetAll);
        group.MapPost("/", AddComment);
        group.MapGet("/{id}", Get);
        group.MapPut("/{id}", EditComment);
        group.MapDelete("/{id}", Delete);
        group.MapGet("/photo/{photoId?}", GetForPhoto);
    }

    public static async Task<Results<
        NotFound<string>, 
        Ok<CommentDto>
    >> Get(
        ICommentRepository repository, 
        [FromRoute] Guid id)
    {
        var comment = await repository.GetAsync(id);

        if (comment is null)
        {
            return TypedResults.NotFound("Comment not found");
        }

        return TypedResults.Ok(new CommentDto
        {
            Author = comment.Author,
            Text = comment.Text,
            Id = comment.Id,
            PhotoId = comment.PhotoId
        });
    }

    public static async Task<
        IEnumerable<CommentDto>
    > GetForPhoto(
        ICommentRepository repository, 
        [FromRoute] Guid photoId = default)
    {
        return (await repository.GetForPhotoAsync(photoId)).Select(c => new CommentDto
        {
            Author = c.Author,
            Text = c.Text,
            Id = c.Id,
            PhotoId = c.PhotoId
        });
    }
    
    public static async Task Delete(
        ICommentRepository repository, 
        [FromRoute] Guid id)
    {
        await repository.DeleteAsync(id);
    }

    public static async Task<Results<
        NotFound<string>,
        Ok<CommentDto>
    >> EditComment(
        ICommentRepository repository,
        [FromRoute] Guid id,
        [FromBody] CommentDto commentDto)
    {
        var comment = await repository.EditAsync(new Comment
        {
            Author = commentDto.Author,
            Id = id,
            PhotoId = commentDto.PhotoId,
            Text = commentDto.Text
        });
        
        if (comment is null)
        {
            return TypedResults.NotFound("Comment not found");
        }

        return TypedResults.Ok(new CommentDto
        {
            Author = comment.Author,
            Text = comment.Text,
            Id = comment.Id,
            PhotoId = comment.PhotoId
        });
    }

    public static async Task<
        IEnumerable<CommentDto>
    > GetAll(
        ICommentRepository repository)
    {
        return (await repository.GetAllAsync()).Select(c => new CommentDto
        {
            Author = c.Author,
            Text = c.Text,
            Id = c.Id,
            PhotoId = c.PhotoId
        });
    }

    public static async Task<Results<
        BadRequest<string>,
        Ok<CommentDto>
    >> AddComment(
        ICommentRepository repository,
        [FromBody] CommentDto commentDto)
    {
        var comment = await repository.AddAsync(new Comment
        {
            Author = commentDto.Author,
            PhotoId = commentDto.PhotoId,
            Text = commentDto.Text,
            Id = Guid.NewGuid()
        });

        return TypedResults.Ok(new CommentDto()
        {
            Author = comment.Author,
            Id = comment.Id,
            PhotoId = comment.PhotoId,
            Text = comment.Text
        });
    }
}