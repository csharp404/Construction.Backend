using Dashboard.Application.Constants;
using Dashboard.Application.Dtos;
using Dashboard.Application.Interfaces;
using Dashboard.Application.Wrappers;
using Dashboard.Domain.Entities.Entity;
using Mapster;

namespace Dashboard.Infrastructure.Services;

public class AttachmentService(IGenericRepository<Attachment> _repositoryAttachment) : IAttachmentService
{
    private readonly string _webApiProjectPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");

   

    public async Task<Response<bool>> SaveAttachmentsWithAgreementId(List<AttachmentDto> attachmentDtos, int agreementId)
    {
        if (attachmentDtos == null || !attachmentDtos.Any())
        {
            return new Response<bool>(false, ResponseMessages.Attachment.NoAttachmentsProvided);
        }

        var uploadsFolder = _webApiProjectPath;

        // Create folder if it doesn't exist
        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }

        try
        {
            var attachmentsToSave = new List<Attachment>();

            foreach (var item in attachmentDtos)
            {
                if (string.IsNullOrEmpty(item.Base64Data))
                {
                    continue; // Skip invalid files
                }

                // Extract file extension from content type or use default
                var fileExtension = GetFileExtensionFromContentType(item.ContentType) ?? ".bin";
                
                // Generate unique filename to avoid conflicts
                var fileName = $"{Guid.NewGuid()}{fileExtension}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                // Convert base64 to bytes and save
                var fileBytes = ConvertBase64ToBytes(item.Base64Data);
                await File.WriteAllBytesAsync(filePath, fileBytes);

                // Create attachment entity with consistent file path
                var attachment = new Attachment
                {
                    FileName = fileName,
                    FilePath = filePath,
                    FileUrl = $"/images/{fileName}",
                    AgreementId = agreementId
                };

                attachmentsToSave.Add(attachment);

                // Update the DTO with the saved file information for consistency
                item.FileName = fileName;
                item.FilePath = filePath;
                
            }

            // Save all attachments to database in one operation
            if (attachmentsToSave.Any())
            {
                await _repositoryAttachment.AddRangeAsync(attachmentsToSave);
            }

            return new Response<bool>(true, ResponseMessages.Attachment.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return new Response<bool>($"{ResponseMessages.Attachment.SaveError}: {ex.Message}");
        }
    }

    private byte[] ConvertBase64ToBytes(string base64String)
    {
        // Remove data URL prefix if present (e.g., "data:image/jpeg;base64,")
        if (base64String.Contains(','))
        {
            base64String = base64String.Split(',')[1];
        }

        return Convert.FromBase64String(base64String);
    }

    private string? GetFileExtensionFromContentType(string? contentType)
    {
        return contentType?.ToLower() switch
        {
            "image/jpeg" or "image/jpg" => ".jpg",
            "image/png" => ".png",
            "image/gif" => ".gif",
            "image/webp" => ".webp",
            "application/pdf" => ".pdf",
            "text/plain" => ".txt",
            "application/msword" => ".doc",
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document" => ".docx",
            "application/vnd.ms-excel" => ".xls",
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" => ".xlsx",
            _ => null
        };
    }

    public async Task<Response<GetAttachmentMetaData?>> GetAttachmentByIdAsync(int id)
    {
        try
        {
            var attachment = await _repositoryAttachment.GetByIdAsync(id);
            if (attachment == null)
            {
                return new Response<GetAttachmentMetaData?>(null, ResponseMessages.Attachment.NotFound);
            }
            var attachmentData = attachment.Adapt<GetAttachmentMetaData>();
            return new Response<GetAttachmentMetaData?>(attachmentData, ResponseMessages.Attachment.RetrievedSuccessfully);
        }
        catch (Exception ex)
        {
            return new Response<GetAttachmentMetaData?>($"{ResponseMessages.Attachment.RetrieveError}: {ex.Message}");
        }
    }

    public async Task<Response<List<GetAttachmentMetaData>>> GetAttachmentsByAgreementIdAsync(int agreementId)
    {
        try
        {

            var attachmentsQuery = await _repositoryAttachment.Where(a => a.AgreementId == agreementId);
            var attachments = attachmentsQuery.ToList();
            var attachmentData = attachments.Adapt<List<GetAttachmentMetaData>>();
            return new Response<List<GetAttachmentMetaData>>(attachmentData, ResponseMessages.Attachment.ListRetrievedSuccessfully);
        }
        catch (Exception ex)
        {
            return new Response<List<GetAttachmentMetaData>>($"{ResponseMessages.Attachment.ListRetrieveError}: {ex.Message}");
        }
    }

    public async Task<Response<AttachmentDownloadDto?>> DownloadAttachmentAsync(int id)
    {
        try
        {
            var attachment = await _repositoryAttachment.GetByIdAsync(id);
            if (attachment == null)
            {
                return new Response<AttachmentDownloadDto?>(null, ResponseMessages.Attachment.NotFound);
            }

            // Check if the file exists on disk
            if (!File.Exists(attachment.FilePath))
            {
                return new Response<AttachmentDownloadDto?>(null, ResponseMessages.Attachment.FileNotFound);
            }

            // Read the file content
            var fileContent = await File.ReadAllBytesAsync(attachment.FilePath);
            
            // Determine content type based on file extension
            var contentType = GetContentTypeFromFileName(attachment.FileName);
            
            var downloadData = new AttachmentDownloadDto
            {
                FileName = attachment.FileName,
                ContentType = contentType,
                FileContent = fileContent,
                FileSize = fileContent.Length
            };

            return new Response<AttachmentDownloadDto?>(downloadData, ResponseMessages.Attachment.DownloadPreparedSuccessfully);
        }
        catch (Exception ex)
        {
            return new Response<AttachmentDownloadDto?>($"{ResponseMessages.Attachment.DownloadError}: {ex.Message}");
        }
    }

    private string GetContentTypeFromFileName(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLower();
        return extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            ".pdf" => "application/pdf",
            ".txt" => "text/plain",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".xls" => "application/vnd.ms-excel",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            _ => "application/octet-stream"
        };
    }
}