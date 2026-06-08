using Kavita.Models.Entities.Enums;
using Kavita.Models.Parser;

namespace Kavita.API.Services;

public interface IReadingItemService
{
    int GetNumberOfPages(string filePath, MangaFormat format, bool ignoreInvalidEpubNavFile = false);
    string GetCoverImage(string filePath, string fileName, MangaFormat format, EncodeFormat encodeFormat, CoverImageSize size = CoverImageSize.Default, bool ignoreInvalidEpubNavFile = false);
    void Extract(string fileFilePath, string targetDirectory, MangaFormat format, int imageCount = 1);
    ParserInfo? ParseFile(string path, string rootPath, string libraryRoot, LibraryType type, bool enableMetadata, bool ignoreInvalidEpubNavFile = false);
}
