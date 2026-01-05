using OfficeOpenXml;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using projectWeb.Application.DTOs;

public static class ExcelReader
{
    public static List<ExcelDto> ReadUsers(IFormFile file)
    {
      
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        using var stream = file.OpenReadStream();
        using var package = new ExcelPackage(stream);
        var worksheet = package.Workbook.Worksheets[0];
        var rowCount = worksheet.Dimension.Rows;

        var users = new List<ExcelDto>();
        for (int row = 2; row <= rowCount; row++)
        {
            var user = new ExcelDto
            {
                Document = worksheet.Cells[row, 1].Text,
                FirstName = worksheet.Cells[row, 2].Text,
                LastName = worksheet.Cells[row, 3].Text,
                BirthDate = DateTime.TryParse(worksheet.Cells[row, 4].Text, out var bd) ? bd : null,
                Address = worksheet.Cells[row, 5].Text,
                Phone = worksheet.Cells[row, 6].Text,
                Email = worksheet.Cells[row, 7].Text,
                Position = worksheet.Cells[row, 8].Text,
                Salary = decimal.TryParse(worksheet.Cells[row, 9].Text, out var s) ? s : null,
                HireDate = DateTime.TryParse(worksheet.Cells[row, 10].Text, out var hd) ? hd : null,
                Status = worksheet.Cells[row, 11].Text,
                EducationLevel = worksheet.Cells[row, 12].Text,
                ProfessionalProfile = worksheet.Cells[row, 13].Text,
                Department = worksheet.Cells[row, 14].Text
            };
            users.Add(user);
        }

        return users;
    }
}