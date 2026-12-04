using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;
using NextVibe.Data;
using NextVibe.Services;
using Xunit;

namespace NextVibe.Tests;

public class ColorPaletteServiceTests
{
    private static readonly List<string> FallbackPalette = new()
    {
        "#6d5efc",
        "#ff5964",
        "#35a7ff",
        "#ffc857"
    };

    private static ColorPaletteService CreateService()
    {
        var dbOptions = new DbContextOptionsBuilder<AppDbContext>().Options;
        var db = new AppDbContext(dbOptions);
        var env = new FakeWebHostEnvironment();
        var logger = NullLogger<ColorPaletteService>.Instance;

        return new ColorPaletteService(db, env, logger);
    }

    private static string GetCommittedAlbumCoverPath()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);

        while (dir != null)
        {
            var candidate = Path.Combine(
                dir.FullName,
                "wwwroot",
                "images",
                "albums",
                "Nirvana",
                "In_Utero.jpg");

            if (File.Exists(candidate))
            {
                return candidate;
            }

            dir = dir.Parent;
        }

        throw new FileNotFoundException("Could not locate test album cover image in wwwroot/images/albums.");
    }

    [Fact]
    public void ExtractDominantColors_ValidAlbumCover_ReturnsFourHexColorsWithoutFallback()
    {
        var service = CreateService();
        var imagePath = GetCommittedAlbumCoverPath();
        Assert.True(File.Exists(imagePath));

        var colors = service.ExtractDominantColors(imagePath, 4);

        Assert.Equal(4, colors.Count);
        foreach (var color in colors)
        {
            Assert.Matches("^#[0-9A-F]{6}$", color);
        }

        // Ensure SkiaSharp decoded and quantized the image rather than returning the fallback palette
        Assert.NotEqual(FallbackPalette, colors, StringComparer.OrdinalIgnoreCase);
    }

    [Fact]
    public void ExtractDominantColors_MissingImage_ReturnsFallbackPalette()
    {
        var service = CreateService();
        var missingPath = Path.Combine(Path.GetTempPath(), $"missing-{Guid.NewGuid():N}.jpg");

        var colors = service.ExtractDominantColors(missingPath, 4);

        Assert.Equal(FallbackPalette, colors);
    }

    private sealed class FakeWebHostEnvironment : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = "NextVibe";
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string WebRootPath { get; set; } = string.Empty;
        public string EnvironmentName { get; set; } = "Development";
        public string ContentRootPath { get; set; } = string.Empty;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
