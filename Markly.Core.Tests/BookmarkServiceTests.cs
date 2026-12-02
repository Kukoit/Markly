using System.Threading.Tasks;
using Markly.Core.Models;
using Markly.Core.Services;
using Xunit;

namespace Markly.Core.Tests
{
    public class BookmarkServiceTests
    {
        [Fact]
        public async Task ToggleFavorite_SwitchesFavoriteOn()
        {
            // Arrange: a user with one bookmark that is not a favorite
            using var db = new TestDatabase();
            var userId = db.AddUser("user-1");
            var service = new BookmarkService(db.Context);

            var bookmark = new Bookmark
            {
                Url = "https://amazon.de",
                Title = "Example",
                Description = ""
            };
            await service.AddBookmarkAsync(bookmark, userId);

            // Act: click the star
            await service.ToggleFavoriteAsync(bookmark.Id, userId);

            // Assert: the bookmark is now a favorite
            var result = await service.GetBookmarkAsync(bookmark.Id, userId);
            Assert.NotNull(result);
            Assert.True(result.IsFavorite);
        }
    }
}