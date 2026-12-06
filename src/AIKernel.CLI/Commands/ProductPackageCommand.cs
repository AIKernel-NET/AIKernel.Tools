using System.Runtime.InteropServices;
using System.Text.Json;
using AIKernel.Contracts.PackageManagement;
using AIKernel.Core.Packages;
using AIKernel.Providers.PackageSources;

namespace AIKernel.CLI.Commands;

internal static class ProductPackageCommand
{
    internal const string Usage = """
        aik repo add <source-id> <https-catalog-url> | repo list | repo remove <source-id>
        aik install [<source-id>/]<dotted-id>:<version|last>
        aik packages | mounts | mount <installation-id> </logical/path>
        aik unmount <mount-id> | remove <installation-id>
        Set AIKERNEL_VFS_ROOT to the Monolith VFS root. Artifacts and receipts are stored in its packages subdirectory.
        """;
    internal static async Task<int> Run(string command,string[] args,CancellationToken ct)
    {
        if(args is ["--help"] or ["-h"] or ["help"]) { Console.WriteLine(Usage);return 0; }
        try
        {
            var root=Environment.GetEnvironmentVariable("AIKERNEL_VFS_ROOT");
            if(string.IsNullOrWhiteSpace(root) || !Directory.Exists(root))throw new ArgumentException("Set AIKERNEL_VFS_ROOT to an existing operator-owned directory.");
            using var client=CatalogPackageSource.CreateTransport();
            var store=new PackageStore(Path.Combine(root,"packages"),r=>new CatalogPackageSource(r,client));
            var registry=(IPackageRepositoryRegistry)store;var installer=(IPackageInstaller)store;var mounts=(IPackageMountTable)store;
            switch(command,args)
            {
                case ("repo",["add",var name,var url]):return Print(await registry.AddAsync(new(name,new Uri(url)),ct));
                case ("repo",["list"]):return Print(await registry.ListAsync(ct));
                case ("repo",["remove",var id]):return Print(await registry.RemoveAsync(id,ct));
                case ("packages",[]):return Print(await installer.ListAsync(ct));
                case ("mounts",[]):return Print(await mounts.ListAsync(ct));
                case ("mount",[var id,var path]):return Print(await mounts.MountAsync(id,path,ct));
                case ("unmount",[var id]):return Print(await mounts.UnmountAsync(id,ct));
                case ("remove",[var id]):return Print(await installer.RemoveAsync(id,ct));
                case ("install",[var requested]):
                    var parts=requested.Split(':');
                    if(parts.Length!=2 || parts.Any(string.IsNullOrWhiteSpace))break;
                    var names=parts[0].Split('/');if(names.Length>2 || names.Any(string.IsNullOrWhiteSpace))break;
                    PackageSourceId? source=names.Length==2 ? CatalogPackageSource.Identity(names[0]) : null;
                    var rootRequirement=new PackageRequirement(names[^1],parts[1]=="last"?new PackageVersionRequest.LatestStable():new PackageVersionRequest.Exact(parts[1]),source);
                    var target=new PackageTarget {RuntimeIdentifier=RuntimeInformation.RuntimeIdentifier,TargetFramework="net11.0",
                        PythonVersion=Environment.GetEnvironmentVariable("AIKERNEL_PACKAGE_PYTHON_VERSION"),
                        PythonWheelTags=(Environment.GetEnvironmentVariable("AIKERNEL_PACKAGE_WHEEL_TAGS")??"").Split(',',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries)};
                    var plan=await store.ResolveAsync(rootRequirement,target,ct);
                    if(plan is not PackageResult<PackageResolution>.Succeeded ok)return Print(plan);
                    return Print(await store.InstallAsync(ok.Value,ct));
            }
            Console.Error.WriteLine(Usage);return 2;
        }
        catch(Exception e) when(e is ArgumentException or FormatException or IOException or InvalidDataException or System.Security.Cryptography.CryptographicException or UnauthorizedAccessException)
        {Console.Error.WriteLine(e.Message);return 1;}
    }
    private static int Print<T>(PackageResult<T> result)
    {
        if(result is PackageResult<T>.Succeeded ok){Console.WriteLine(JsonSerializer.Serialize(ok.Value));return 0;}
        var reason = ((PackageResult<T>.Refused)result).Reason;
        Console.Error.WriteLine(reason == PackageFailure.RepositoryHashConflict
            ? "RepositoryHashConflict: registered repositories report different SHA-256 values for the same package version."
            : reason.ToString());
        return 1;
    }
}
