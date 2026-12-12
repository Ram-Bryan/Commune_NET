using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace ApjCore.Utilitaire
{
    /// <summary>Portage de utilitaire.UtilDownload.</summary>
    public static class UtilDownload
    {
        public static string[] getFolderNameFromFoldersPath(string[] foldersList)
        {
            string[] foldersName = new string[foldersList.Length];
            for (int i = 0; i < foldersList.Length; i++)
            {
                string pathRelativized = foldersList[i].Replace("\\", "/");
                string[] splitBySeparator = pathRelativized.Split('/');
                foldersName[i] = splitBySeparator[splitBySeparator.Length - 1];
            }
            return foldersName;
        }

        public static FileInfo zipDirectories(string[] foldersList)
        {
            string[] foldersName = getFolderNameFromFoldersPath(foldersList);
            return zipDirectories(foldersList, foldersName);
        }

        public static FileInfo zipDirectories(string[] foldersList, string[] foldersName)
        {
            string tempZipPath = Path.Combine(Path.GetTempPath(), "tempZip" + Guid.NewGuid().ToString("N") + ".zip");
            using (FileStream fos = new FileStream(tempZipPath, FileMode.Create, FileAccess.Write))
            using (ZipArchive zos = new ZipArchive(fos, ZipArchiveMode.Create))
            {
                for (int i = 0; i < foldersList.Length; i++)
                {
                    string folderPath = foldersList[i];
                    string folderName = foldersName[i];
                    DirectoryInfo sourceDir = new DirectoryInfo(folderPath);
                    addFolderToZip(sourceDir, sourceDir, zos, folderName);
                }
            }
            return new FileInfo(tempZipPath);
        }

        public static void addFolderToZip(DirectoryInfo rootDir, DirectoryInfo sourceDir, ZipArchive zos, string folderName)
        {
            if (!sourceDir.Exists)
            {
                return;
            }
            foreach (FileInfo file in sourceDir.GetFiles("*", SearchOption.AllDirectories))
            {
                string relativePath = file.FullName.Substring(rootDir.FullName.Length).TrimStart(Path.DirectorySeparatorChar, '/');
                string entryName = folderName + "/" + relativePath.Replace("\\", "/");
                ZipArchiveEntry entry = zos.CreateEntry(entryName);
                using (Stream entryStream = entry.Open())
                using (FileStream input = file.OpenRead())
                {
                    input.CopyTo(entryStream);
                }
            }
        }
    }
}
