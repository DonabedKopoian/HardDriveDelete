using HardDriveDelete;

Console.WriteLine(@"It is recommended to run this program after an operating system reset.
If that has not been done, close this window, back up all important data,
and return the operating system to its default state, then run this program

If you are running this program on a non-OS drive, this step is not necessary.

Press Enter to proceed");
Console.ReadLine();

Console.Write("Please enter the drive letter(s) to wipe: ");
string? driveName = Console.ReadLine();
DriveInfo? driveInfo = null;

while (driveInfo is null)
{
	try
	{
		if (driveName is not null)
		{
			driveInfo = new DriveInfo(driveName);
		}
		else
		{
			throw new NullReferenceException($"{nameof(driveName)} was not properly set");
		}
	}
	catch
	{
		Console.Write("Please enter a valid drive letter(s): ");
		driveName = Console.ReadLine();
	}
}

long totalFreeSpace = driveInfo.TotalFreeSpace;
decimal tempSpace = totalFreeSpace;
int byteSuffix = 0;
while (tempSpace / 1024 >= 1.00m)
{
	byteSuffix++;
	tempSpace /= 1024;
}

Suffix byteDisplay = (Suffix)byteSuffix;

Console.WriteLine($"There are {tempSpace:F2} {byteDisplay}Bytes free space remaining on drive {driveName}");

// Slice free space into chunks of 100 files.
int totalFiles = 100;
long fileSize = totalFreeSpace / totalFiles;
int fileNumber = 1;
Guid fileName = Guid.NewGuid();

while (totalFreeSpace > 0)
{
	FileStream? tempFile = null;
	try
	{
		tempFile = new FileStream(
			@$"{driveName}:\{fileName}{fileNumber:D3}.nil",
			FileMode.Create,
			FileAccess.Write,
			FileShare.Read,
			1024 * 1024 * 8,
			FileOptions.WriteThrough);
	}
	catch (Exception e)
	{
		if (e is UnauthorizedAccessException)
		{
			Console.WriteLine("Please exit this program and run as an administrator.");
		}
		else
		{
			Console.WriteLine($"Exception of type {e.GetType()} occurred: {e}");
		}
		Console.ReadLine();
	}
	Console.WriteLine($"File {fileNumber} successfully created.");

	// refresh driveInfo
#pragma warning disable CS8604 // Possible null reference argument.
	driveInfo = new DriveInfo(driveName);
#pragma warning restore CS8604 // Possible null reference argument.
	totalFreeSpace = driveInfo.TotalFreeSpace;

	if (totalFreeSpace < fileSize)
	{
		fileSize = totalFreeSpace;
	}

	if (tempFile is not null)
	{
		for (long i = 0; i < fileSize; i++)
		{
			tempFile.WriteByte(0);
		}
	}

	Console.WriteLine($"Progress: {fileNumber++ * 100.00m / totalFiles:F2}%");
}

Console.WriteLine($"Hard drive is now full!  Please validate, then delete the *.nil files from {driveName}:\\.");
Console.ReadLine();