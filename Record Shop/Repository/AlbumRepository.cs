using Microsoft.EntityFrameworkCore;
using Record_Shop.Model;
using RecordShop.API.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Record_Shop.Repository
{
    public class AlbumRepository : IAlbumRepository
    {
        private readonly AppDbContext _context;

        public AlbumRepository(AppDbContext context)
        {
            _context = context;
        }

        // --- Basic CRUD ---

        public async Task<IEnumerable<Album>> GetAllAsync()
        {
            return await _context.Albums.ToListAsync();
        }

        public async Task<Album?> GetByIdAsync(int id)
        {
            return await _context.Albums.FindAsync(id);
        }

        public async Task AddAsync(Album album)
        {
            await _context.Albums.AddAsync(album);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Album album)
        {
            // Fetch the existing record to avoid tracking conflicts
            var existingAlbum = await _context.Albums.FindAsync(album.Id);

            if (existingAlbum != null)
            {
                // Map the new values onto the existing entity
                existingAlbum.Title = album.Title;
                existingAlbum.Artist = album.Artist;
                existingAlbum.Genre = album.Genre;
                existingAlbum.ReleaseYear = album.ReleaseYear;
                existingAlbum.Stock = album.Stock;

                // SaveChanges tracks the changes made to the properties above
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var album = await _context.Albums.FindAsync(id);
            if (album != null)
            {
                _context.Albums.Remove(album);
                await _context.SaveChangesAsync();
            }
        }

        // --- Filtering/Searching ---

        public async Task<IEnumerable<Album>> GetByArtistAsync(string artist)
        {
            return await _context.Albums
                .Where(a => a.Artist.ToLower().Contains(artist.ToLower()))
                .ToListAsync();
        }

        public async Task<IEnumerable<Album>> GetByYearAsync(int year)
        {
            return await _context.Albums
                .Where(a => a.ReleaseYear == year)
                .ToListAsync();
        }
        public async Task<IEnumerable<Album>> GetByGenreAsync(string genre)
        {
            // Ensure we handle potential nulls, whitespace, and case sensitivity
            if (string.IsNullOrWhiteSpace(genre)) return Enumerable.Empty<Album>();

            var normalizedGenre = genre.Trim().ToLower();

            return await _context.Albums
                                 .Where(a => a.Genre != null && a.Genre.Trim().ToLower() == normalizedGenre)
                                 .ToListAsync();
        }
        public async Task<Album?> GetByNameAsync(string name)
        {
            return await _context.Albums
                .FirstOrDefaultAsync(a => a.Title.ToLower() == name.ToLower());
        }
    }
}