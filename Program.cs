using System.CommandLine;
using DominantColorExtraction;

var rootCommand = new RootCommand("Extract Dominant Colors of Image");

var imgPathOption = new Option<FileInfo>("image_path", ["--path", "-p"])
{
    Required = true
}.AcceptExistingOnly();
string[] allowedExtensions = [".jpg", ".jpeg", ".png", ".bmp"];
imgPathOption.Validators.Add(result =>
{
    var file = result.GetValue(imgPathOption);
    if (file != null)
    {
        var extension = file.Extension.ToLower();
        if (!allowedExtensions.Contains(extension))
        {
            result.AddError($"not support file type: {extension}. only support: {string.Join(", ", allowedExtensions)}");
        }
    }
});
var colorNumberOption = new Option<int>("color_number", ["--K", "-k"]) { Required = true };
colorNumberOption.Validators.Add(result =>
{
    var k = result.GetValue(colorNumberOption);
    if (k <= 0 || k > 10)
    {
        result.AddError($"k must from 1 to 10");
    }
});

var kmeansCommand = new Command("kmeans", "use KMeans to calc");
kmeansCommand.Options.Add(imgPathOption);
kmeansCommand.Options.Add(colorNumberOption);
kmeansCommand.SetAction((parseResult) =>
{
    try
    {
        var imgFileInfo = parseResult.GetValue(imgPathOption) ?? throw new Exception("file not exists.");
        new KMeans(imgFileInfo.ToRgbList(), parseResult.GetValue(colorNumberOption)).Extract().Print();
        return 0;
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Error.WriteLine($"err: {ex.Message}");
        Console.ResetColor();
        return 1;
    }
});
rootCommand.Subcommands.Add(kmeansCommand);

var medianCutCommand = new Command("median", "use Median Cut to calc");
medianCutCommand.Options.Add(imgPathOption);
medianCutCommand.Options.Add(colorNumberOption);
medianCutCommand.SetAction((parseResult) =>
{
    try
    {
        var imgFileInfo = parseResult.GetValue(imgPathOption) ?? throw new Exception("file not exists.");
        new MedianCut(imgFileInfo.ToRgbList(), parseResult.GetValue(colorNumberOption)).Extract().Print();
        return 0;
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Error.WriteLine($"err: {ex.Message}");
        Console.ResetColor();
        return 1;
    }
});
rootCommand.Subcommands.Add(medianCutCommand);

var octreeCommand = new Command("octree", "use Octree to calc");
octreeCommand.Options.Add(imgPathOption);
octreeCommand.Options.Add(colorNumberOption);
octreeCommand.SetAction((parseResult) =>
{
    try
    {
        var imgFileInfo = parseResult.GetValue(imgPathOption) ?? throw new Exception("file not exists.");
        new Octree(imgFileInfo.ToRgbList(), parseResult.GetValue(colorNumberOption)).Extract().Print();
        return 0;
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Error.WriteLine($"err: {ex.Message}");
        Console.ResetColor();
        return 1;
    }
});
rootCommand.Subcommands.Add(octreeCommand);

return await rootCommand.Parse(args).InvokeAsync();
