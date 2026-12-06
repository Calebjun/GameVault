// Author: Alison
// Purpose: AppDbContext for GameVault application, managing database access and entity sets.

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GameVault.Api.Models;

namespace GameVault.Api.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<GameStudio> GameStudios { get; set; }
    public DbSet<VideoGame> VideoGames { get; set; }
    public DbSet<GameReview> GameReviews { get; set; }
}