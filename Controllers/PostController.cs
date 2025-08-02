using Blog.Core.Dtos;
using BlogApp.Core.Entities;
using BlogApp.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BlogAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PostsController : ControllerBase
    {
        private readonly IPostRepository _postRepository;
        private readonly ILogger<PostsController> _logger;

        public PostsController(IPostRepository postRepository, ILogger<PostsController> logger)
        {
            _postRepository = postRepository;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PostDto>>> GetAllPosts()
        {
            try
            {
                _logger.LogInformation("GET /api/posts - Retrieving all posts");
                var posts = await _postRepository.GetAllPostsAsync();
                var postDtos = posts.Select(MapToDto);
                return Ok(postDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all posts");
                return StatusCode(500, "An error occurred while retrieving posts");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PostDto>> GetPost(int id)
        {
            try
            {
                _logger.LogInformation("GET /api/posts/{PostId} - Retrieving specific post", id);
                var post = await _postRepository.GetPostByIdAsync(id);

                if (post == null)
                {
                    _logger.LogWarning("Post with ID {PostId} not found", id);
                    return NotFound($"Post with ID {id} not found");
                }

                return Ok(MapToDto(post));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving post with ID {PostId}", id);
                return StatusCode(500, "An error occurred while retrieving the post");
            }
        }

        [HttpGet("author/{authorId}")]
        public async Task<ActionResult<IEnumerable<PostDto>>> GetPostsByAuthor(int authorId)
        {
            try
            {
                _logger.LogInformation("GET /api/posts/author/{AuthorId} - Retrieving posts by author", authorId);
                var posts = await _postRepository.GetPostsByAuthorAsync(authorId);
                var postDtos = posts.Select(MapToDto);
                return Ok(postDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving posts for author {AuthorId}", authorId);
                return StatusCode(500, "An error occurred while retrieving posts by author");
            }
        }

        [HttpGet("category-stats")]
        public async Task<ActionResult<Dictionary<string, int>>> GetPostCountByCategory()
        {
            try
            {
                _logger.LogInformation("GET /api/posts/category-stats - Retrieving post count by category");
                var stats = await _postRepository.GetPostCountByCategoryAsync();
                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving post count by category");
                return StatusCode(500, "An error occurred while retrieving category statistics");
            }
        }

        [HttpPost]
        public async Task<ActionResult<PostDto>> CreatePost(CreatePostDto createPostDto)
        {
            try
            {
                _logger.LogInformation("POST /api/posts - Creating new post");

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var post = new Post
                {
                    Title = createPostDto.Title,
                    Content = createPostDto.Content,
                    AuthorId = createPostDto.AuthorId,
                    CategoryId = createPostDto.CategoryId
                };

                var createdPost = await _postRepository.CreatePostAsync(post);
                return CreatedAtAction(nameof(GetPost), new { id = createdPost.Id }, MapToDto(createdPost));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating new post");
                return StatusCode(500, "An error occurred while creating the post");
            }
        }

        [HttpPut("{id}/category")]
        public async Task<IActionResult> UpdatePostCategory(int id, UpdatePostCategoryDto updateDto)
        {
            try
            {
                _logger.LogInformation("PUT /api/posts/{PostId}/category - Updating post category", id);

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var success = await _postRepository.UpdatePostCategoryAsync(id, updateDto.CategoryId);

                if (!success)
                {
                    return NotFound($"Post with ID {id} not found or category update failed");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating category for post {PostId}", id);
                return StatusCode(500, "An error occurred while updating the post category");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePost(int id)
        {
            try
            {
                _logger.LogInformation("DELETE /api/posts/{PostId} - Deleting post", id);
                var success = await _postRepository.DeletePostAsync(id);

                if (!success)
                {
                    return NotFound($"Post with ID {id} not found");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting post {PostId}", id);
                return StatusCode(500, "An error occurred while deleting the post");
            }
        }

        private static PostDto MapToDto(Post post)
        {
            return new PostDto
            {
                Id = post.Id,
                Title = post.Title,
                Content = post.Content,
                CreatedAt = post.CreatedAt,
                UpdatedAt = post.UpdatedAt,
                AuthorId = post.AuthorId,
                CategoryId = post.CategoryId,
                AuthorName = post.Author?.Name ?? "Unknown",
                CategoryName = post.Category?.Name ?? "Unknown"
            };
        }
    }
}
